using WebAPI.DBContext;

namespace WebAPI.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Job> Jobs { get; }
        IRepository<Location> Locations { get; }
        IRepository<Department> Departments { get; }
        Task<int> SaveChangesAsync();
    }
}
