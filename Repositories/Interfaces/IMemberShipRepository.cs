using GymMangement.Models;
using System.Linq.Expressions;

namespace GymMangement.Repositories.Interfaces
{
    public interface IMemberShipRepository : IGeneraicRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMemberShipsWithMembersAndPlansAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);

        // The member's active or upcoming membership (not expired), or null
        Task<MemberShip?> GetCurrentMemberShipAsync(int memberId, bool tracking = false, CancellationToken ct = default);
    }
}
