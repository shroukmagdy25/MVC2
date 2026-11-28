using MVC2.Entities;

namespace MVC2.Interfaces
{
    public interface IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);
        public Task<Plan?> FindPlanByIdAsync(int id, CancellationToken ct = default);

        public Task<int> UpdatedPlanAsync(CancellationToken ct);
    }
}
