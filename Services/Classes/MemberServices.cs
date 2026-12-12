using AutoMapper;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using GymMangement.Services.Interface;
using GymMangement.ViewModel;

namespace GymMangement.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        readonly IMemberRepository _memberRepository;
        readonly IMemberShipRepository _memberShipRepository;
        readonly IMapper _mapper;

        public MemberServices(IMemberRepository memberRepository, IMemberShipRepository memberShipRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(MemberCreateViewModel memberCreateViewModel, CancellationToken cancellationToken = default)
        {
            var member = _mapper.Map<Member>(memberCreateViewModel);
            var result = await _memberRepository.AddAsync(member, cancellationToken);
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken)
        {
            var members = await _memberRepository.GetAllAsync(cancellationToken: cancellationToken);

            if (members == null)
            {
                throw new Exception("No members found");
            }

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetByIdMembersAsync(int id, CancellationToken cancellationToken)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
            if (member == null)
            {
                return null;
            }
            var details = _mapper.Map<MemberDetailsViewModel>(member);

            // current plan panel on Details / warning on Delete
            var current = await _memberShipRepository.GetCurrentMemberShipAsync(id, ct: cancellationToken);
            if (current != null)
            {
                details.PlanName = current.Plans?.Name ?? "Unknown plan";
                details.MembershipStatus = current.Status;
                details.MembershipStartDate = current.StartDate?.ToString("d MMM yyyy") ?? "-";
                details.MembershipEndDate = current.EndDate?.ToString("d MMM yyyy") ?? "-";
            }
            return details;
        }

        public async Task<MemberUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken cancellationToken)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
            if (member == null)
            {
                return null;
            }
            return _mapper.Map<MemberUpdateViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, MemberUpdateViewModel memberUpdateViewModel, CancellationToken cancellationToken)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
            if (member == null)
            {
                return false;
            }

            // copies Name/Email/Phone + Address fields onto the existing member
            _mapper.Map(memberUpdateViewModel, member);

            var result = await _memberRepository.UpdateAsync(member, cancellationToken);
            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken cancellationToken)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
            if (member == null)
            {
                return false;
            }

            // a member with an active/upcoming membership can't be deleted
            if (await _memberShipRepository.GetCurrentMemberShipAsync(id, ct: cancellationToken) != null)
            {
                return false;
            }

            var result = await _memberRepository.DeleteAsync(member, cancellationToken);
            return result > 0;
        }
    }
}
