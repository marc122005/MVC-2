using AutoMapper;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using GymMangement.Services.Interface;
using GymMangement.ViewModel;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangement.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        readonly IMemberShipRepository _memberShipRepository;
        readonly IMemberRepository _memberRepository;
        readonly IPlanRepository _planRepository;
        readonly IMapper _mapper;

        public MemberShipService(
            IMemberShipRepository memberShipRepository,
            IMemberRepository memberRepository,
            IPlanRepository planRepository,
            IMapper mapper)
        {
            _memberShipRepository = memberShipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var memberships = await _memberShipRepository.GetAllMemberShipsWithMembersAndPlansAsync(m => m.EndDate >= now, ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }

        public async Task<CreateMemberShipViewModel> GetCreateModelAsync(int? memberId, CancellationToken ct = default)
        {
            var model = new CreateMemberShipViewModel { MemberId = memberId ?? 0 };
            await FillSelectListsAsync(model, ct);
            return model;
        }

        public async Task FillSelectListsAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            // members who already have an active/upcoming membership can't get another one
            var busyMemberIds = (await _memberShipRepository.GetAllMemberShipsWithMembersAndPlansAsync(m => m.EndDate >= now, ct))
                .Select(m => m.MemberId)
                .ToHashSet();

            var members = await _memberRepository.GetAllAsync(cancellationToken: ct);
            model.Members = members
                .Where(m => !busyMemberIds.Contains(m.Id))
                .OrderBy(m => m.Name)
                .Select(m => new SelectListItem($"{m.Name} ({m.Phone})", m.Id.ToString(), m.Id == model.MemberId))
                .ToList();

            var plans = await _planRepository.GetAllAsync(cancellationToken: ct);
            model.Plans = plans
                .Where(p => p.IsActive)
                .OrderBy(p => p.DurationDays)
                .Select(p => new SelectListItem($"{p.Name} · {p.DurationDays} days · {p.Price:N0} EGP", p.Id.ToString(), p.Id == model.PlanId))
                .ToList();
        }

        public async Task<(bool Success, string? Error)> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(model.MemberId, cancellationToken: ct);
            if (member == null)
                return (false, "Member not found.");

            var plan = await _planRepository.GetByIdAsync(model.PlanId, cancellationToken: ct);
            if (plan == null)
                return (false, "Plan not found.");
            if (!plan.IsActive)
                return (false, $"{plan.Name} is paused, so it can't be sold right now.");

            if (model.StartDate < DateOnly.FromDateTime(DateTime.Today))
                return (false, "Start date can't be in the past.");

            var current = await _memberShipRepository.GetCurrentMemberShipAsync(model.MemberId, ct: ct);
            if (current != null)
                return (false, $"{member.Name} already has a {current.Status.ToLower()} membership ({current.Plans?.Name}). Cancel it first.");

            var start = model.StartDate.ToDateTime(TimeOnly.MinValue);
            var membership = new MemberShip
            {
                MemberId = member.Id,
                PlansId = plan.Id,
                StartDate = start,
                EndDate = start.AddDays(plan.DurationDays)
            };

            var result = await _memberShipRepository.AddAsync(membership, ct);
            return result > 0 ? (true, null) : (false, "Failed to create membership.");
        }

        public async Task<(bool Success, string? Error)> CancelMemberShipAsync(int memberId, CancellationToken ct = default)
        {
            var current = await _memberShipRepository.GetCurrentMemberShipAsync(memberId, tracking: true, ct: ct);
            if (current == null)
                return (false, "This member has no active or upcoming membership.");

            int result;
            if (current.Status == "Upcoming")
            {
                // never started -> remove it completely
                result = await _memberShipRepository.DeleteAsync(current, ct);
            }
            else
            {
                // active -> end it now, so it stays in the member's history as expired
                current.EndDate = DateTime.Now;
                result = await _memberShipRepository.SaveChangesAsync(ct);
            }

            return result > 0 ? (true, null) : (false, "Failed to cancel membership.");
        }
    }
}
