using G_ASP_NET_80_MVC.Entities;
using System.Linq.Expressions;

namespace G_ASP_NET_80_MVC.IRepository
{
    public interface IMembershipRepository
    {
        public Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
