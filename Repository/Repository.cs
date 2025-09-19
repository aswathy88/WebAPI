using WebAPI.DBContext;
using WebAPI.Repository.IRepository;

namespace WebAPI.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _ctx;
        public Repository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(T entity) => await _ctx.Set<T>().AddAsync(entity);
        public IQueryable<T> Query() => _ctx.Set<T>().AsQueryable();
        public async Task<T> GetAsync(int id) => await _ctx.Set<T>().FindAsync(id);
        public void Remove(T entity) => _ctx.Set<T>().Remove(entity);
        public void Update(T entity) => _ctx.Set<T>().Update(entity);
    }
}
