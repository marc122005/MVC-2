using GymMangement.Contexts;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangement.Repositories.Classes
{
    public class MemberShipRepository : GeneraicRepository<MemberShip>, IMemberShipRepository
    {
        public MemberShipRepository(GymDBContext context) : base(context)
        {
        }

        // Every membership query loads its member and plan
        protected override IQueryable<MemberShip> Query(bool tracking)
        {
            return base.Query(tracking).Include(m => m.member).Include(m => m.Plans);
        }

        public async Task<IEnumerable<MemberShip>> GetAllMemberShipsWithMembersAndPlansAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            var query = Query(tracking: false);
            if (predicate is not null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public Task<MemberShip?> GetCurrentMemberShipAsync(int memberId, bool tracking = false, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            return Query(tracking)
                .Where(m => m.MemberId == memberId && m.EndDate >= now)
                .OrderBy(m => m.StartDate)
                .FirstOrDefaultAsync(ct);
        }
    }
}
