using GymMangement.Models;
using System.Linq.Expressions;

namespace GymMangement.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);

    }
}
