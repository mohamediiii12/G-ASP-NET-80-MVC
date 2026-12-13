using G_ASP_NET_80_MVC.Entities;

namespace G_ASP_NET_80_MVC.IRepository
{
    public interface IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken cancellationToken = default);
    }
}
