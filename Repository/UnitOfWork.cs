using WebAPI.DBContext;
using WebAPI.Repository.IRepository;

namespace WebAPI.Repository
{
      public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _ctx;
        private IRepository<Job> _jobs;
        private IRepository<Location> _locations;
        private IRepository<Department> _departments;

        public UnitOfWork(AppDbContext ctx) { _ctx = ctx; }

        public IRepository<Job> Jobs => _jobs ??= new Repository<Job>(_ctx);
        public IRepository<Location> Locations => _locations ??= new Repository<Location>(_ctx);
        public IRepository<Department> Departments => _departments ??= new Repository<Department>(_ctx);

        public Task<int> SaveChangesAsync() => _ctx.SaveChangesAsync();
        public void Dispose() => _ctx?.Dispose();
    }
}
