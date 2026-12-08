using GymMangement.Models;

namespace GymMangement.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<int> CreateAsync(Member member, CancellationToken cancellationToken = default);

    }
}
