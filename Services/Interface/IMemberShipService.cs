using GymMangement.ViewModel;

namespace GymMangement.Services.Interface
{
    public interface IMemberShipService
    {
        // Active + upcoming memberships only (expired ones are history)
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);

        Task<CreateMemberShipViewModel> GetCreateModelAsync(int? memberId, CancellationToken ct = default);
        Task FillSelectListsAsync(CreateMemberShipViewModel model, CancellationToken ct = default);

        // Error is null when the action succeeded
        Task<(bool Success, string? Error)> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<(bool Success, string? Error)> CancelMemberShipAsync(int memberId, CancellationToken ct = default);
    }
}
