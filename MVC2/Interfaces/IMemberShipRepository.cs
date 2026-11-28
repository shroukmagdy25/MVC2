using MVC2.Entities;
using System.Linq.Expressions;

namespace MVC2.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct);
    }
}
