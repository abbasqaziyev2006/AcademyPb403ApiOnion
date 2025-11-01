using Academy.Domain.Entities;
using Academy.Domain.Pagination;
using Academy.Domain.Repositories;
using Academy.Infrastructure.DataContext;
using System.Linq.Expressions;

namespace Academy.Infrastructure.Repositories;

public class GroupRepository : EfCoreRepositoryAsync<Group>, IGroupRepository
{
    public GroupRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}