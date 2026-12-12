using GymMangement.Contexts;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Repositories.Classes
{
    public class MemberRepository : GeneraicRepository<Member>, IMemberRepository
    {
        public MemberRepository(GymDBContext context) : base(context)
        {
        }

        // Every member query loads its Address
        protected override IQueryable<Member> Query(bool tracking)
        {
            return base.Query(tracking).Include(m => m.Address);
        }
    }
}
