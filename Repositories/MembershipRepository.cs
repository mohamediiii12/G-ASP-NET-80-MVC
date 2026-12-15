using G_ASP_NET_80_MVC.Contexts;
using G_ASP_NET_80_MVC.Entities;
using G_ASP_NET_80_MVC.IRepository;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace G_ASP_NET_80_MVC.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;
        public MembershipRepository(GymDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate);
        }
    }
}
