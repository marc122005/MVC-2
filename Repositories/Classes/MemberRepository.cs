using GymMangement.Contexts;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        readonly GymDBContext _context;
        public MemberRepository( GymDBContext context)
        {
            _context = context;
        }

        public Task<int> CreateAsync(Member member, CancellationToken cancellationToken = default)
        {
            _context.Members.Add(member);
            return _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Members.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Members
                .AsNoTracking()
                .Include(member => member.Address)
                .SingleOrDefaultAsync(member => member.Id == id, cancellationToken);
        }
    }
}
