using GymMangement.Contexts;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Repositories.Classes
{
    public class TrainerRepository : GeneraicRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDBContext context) : base(context)
        {
        }

        // Every trainer query loads its Address
        protected override IQueryable<Trainer> Query(bool tracking)
        {
            return base.Query(tracking).Include(t => t.Address);
        }

        public Task<bool> HasSessionsAsync(int trainerId, CancellationToken cancellationToken = default)
        {
            return _context.Sessions.AnyAsync(s => s.TrainerId == trainerId, cancellationToken);
        }
    }
}
