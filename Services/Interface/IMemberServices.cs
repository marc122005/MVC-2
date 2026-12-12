using GymMangement.Repositories.Classes;
using GymMangement.ViewModel;

namespace GymMangement.Services.Interface
{
    public interface IMemberServices
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken = default);
        Task<MemberDetailsViewModel?> GetByIdMembersAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> CreateMemberAsync(MemberCreateViewModel memberCreateViewModel, CancellationToken cancellationToken = default);
        Task<MemberUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> UpdateMemberAsync(int id, MemberUpdateViewModel memberUpdateViewModel, CancellationToken cancellationToken = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken cancellationToken = default);
    }
}
