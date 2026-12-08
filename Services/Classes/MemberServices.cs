using GymMangement.Models;
using GymMangement.Models.Enums;
using GymMangement.Repositories.Classes;
using GymMangement.Repositories.Interfaces;
using GymMangement.Services.Interface;
using GymMangement.ViewModel;

namespace GymMangement.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        readonly IMemberRepository _memberRepository;
        

        public MemberServices(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(MemberCreateViewModel memberCreateViewModel, CancellationToken cancellationToken = default)
        {
            var member = new Member
            {
                Name = memberCreateViewModel.Name,
                Email = memberCreateViewModel.Email,
                Phone = memberCreateViewModel.Phone,
                Gender = memberCreateViewModel.Gender,
                DateOfBrith = memberCreateViewModel.DateOfBirth.ToDateTime(TimeOnly.MinValue),
                Address = new Address
                {
                    Building = memberCreateViewModel.BuildingNumber,
                    Street = memberCreateViewModel.Street,
                    City = memberCreateViewModel.City
                }
            };
            var result = await _memberRepository.CreateAsync(member, cancellationToken);
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken)
        {
            var member = await _memberRepository.GetAllAsync(cancellationToken);

            if (member == null)
            {
                throw new Exception("No members found");
            }

            return member.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone
            });
        }

        public async Task<MemberDetailsViewModel?> GetByIdMembersAsync(int id, CancellationToken cancellationToken)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken);
            if (member == null)
            {
                return null;
            }
            return new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBrith.ToString("dd/MM/yyyy"),
                Address = member.Address?.ToString() ?? "Not specified"
            };
            
        }

        
        
    }
}