using MVC2.Context;
using MVC2.Entities;
using System.Linq.Expressions;
using static MVC2.Repositories.MemberShipRepository;

namespace MVC2.Repositories
{
  
        public class MemberShipRepository : IMemberShipRepository
        {
            private readonly GymDbContext _DbContext;
            public MemberShipRepository(GymDbContext dbContext)
            {
                _DbContext = dbContext;
            }

            public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
            {
                return await _DbContext.MemberShips.AnyAsync(predicate, ct);
            }


        }
    }
