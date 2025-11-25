using System;
using System.Threading;
using System.Threading.Tasks;
using WebApplication1.Domain.Entities;

namespace WebApplication1.Domain.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Student> Students { get; }
        IRepository<Course> Courses { get; }
        IRepository<Department> Departments { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<int> CommitWithTransactionAsync();
    }
}
