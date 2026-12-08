using GymMangement.Contexts;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDBContext _context;
        public PlanRepository(GymDBContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Plans plan)
        {
            await _context.Plans.AddAsync(plan);
        }

        public async Task<List<Plans>> GetAllPlans(CancellationToken ct)
        {
            return await _context.Plans.ToListAsync();
        }

        public async Task<Plans?> GetPlanById(int id, CancellationToken ct)
        {
            return await _context.Plans.FindAsync(id, ct);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);

            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new Exception("A concurrency error occurred while updating the plan.", ex);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("An error occurred while updating the plan.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("An unexpected error occurred while updating the plan.", ex);
            }
        }
    }
}
