using G_ASP_NET_80_MVC.Contexts;
using G_ASP_NET_80_MVC.Entities;
using G_ASP_NET_80_MVC.IRepository;
using Microsoft.EntityFrameworkCore;

namespace G_ASP_NET_80_MVC.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>>GetAllPlansAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(cancellationToken);
        }
        
        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Plans.FindAsync([id], cancellationToken);
        }
        public async Task<int> UpdateAsync(CancellationToken cancellationToken = default)
        {
            try
            {
               return await _dbContext.SaveChangesAsync(cancellationToken);
                
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
