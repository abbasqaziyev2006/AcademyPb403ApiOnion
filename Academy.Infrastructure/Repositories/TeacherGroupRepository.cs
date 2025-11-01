using Academy.Domain.Entities;
using Academy.Domain.Repositories;
using Academy.Infrastructure.DataContext;

namespace Academy.Infrastructure.Repositories;

public partial class StudentRepository
{
    public class TeacherGroupRepository : EfCoreRepositoryAsync<TeacherGroup>, ITeacherGroupRepository
    {
        public TeacherGroupRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

    }
}
