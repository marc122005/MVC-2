using GymMangement.Repositories.Classes;
using GymMangement.ViewModel;

namespace GymMangement.Services.Interface
{
    public interface IMemberServices
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken = default);
        Task<MemberDetailsViewModel?> GetByIdMembersAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> CreateMemberAsync(MemberCreateViewModel memberCreateViewModel, CancellationToken cancellationToken = default);



    }
}
