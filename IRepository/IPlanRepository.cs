using G_ASP_NET_80_MVC.Entities;

namespace G_ASP_NET_80_MVC.IRepository
{
    public interface IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken cancellationToken = default);
        public Task<Plan?> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default);
        public Task<int> UpdateAsync(CancellationToken cancellationToken = default);
    }
    
    }
