using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebAPI.BusinessLogic.IBusinessLogic;
using WebAPI.DBContext;
using WebAPI.Models;
using WebAPI.Repository.IRepository;

namespace WebAPI.BusinessLogic
{
    public class JobBusinessLogic : IJobBusinessLogic
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public JobBusinessLogic(IUnitOfWork uow, IMapper mapper)
        { _uow = uow; _mapper = mapper; }

        public async Task<int> AddJob(AddjobEntity dto)
        {
            var job = new Job
            {
                Title = dto.Title,
                Description = dto.Description,
                DepartmentId = dto.DepartmentId,
                LocationId = dto.LocationId,
                PostedDate = DateTime.UtcNow,
                ClosingDate = dto.ClosingDate
            };

            // Simple code generator: JOB-{ticks % 100000}
            job.Code = $"JOB-{DateTime.UtcNow.Ticks % 100000}";

            await _uow.Jobs.AddAsync(job);
            await _uow.SaveChangesAsync();
            return job.Id;
        }

        public async Task UpdateJob(int id, UpdateJobEntity dto)
        {
            var job = await _uow.Jobs.GetAsync(id);
            if (job == null) throw new KeyNotFoundException($"Job {id} not found");

            job.Title = dto.Title;
            job.Description = dto.Description;
            job.LocationId = dto.LocationId;
            job.DepartmentId = dto.DepartmentId;
            job.ClosingDate = dto.ClosingDate;

            _uow.Jobs.Update(job);
            await _uow.SaveChangesAsync();
        }

        public async Task<JobDetailEntity> GetByIdAsync(int id)
        {
            var q = _uow.Jobs.Query()
                .Where(j => j.Id == id)
                .Include(j => j.Location)
                .Include(j => j.Department);

            var job = await q.SingleOrDefaultAsync();
            if (job == null) return null;
            return _mapper.Map<JobDetailEntity>(job);
        }

        public async Task<PagedResult<JobListItemEntity>> ListAsync(JobListRequestEntity req)
        {
            var q = _uow.Jobs.Query()
                .Include(j => j.Location)
                .Include(j => j.Department)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(req.Q))
            {
                var qLower = req.Q.ToLower();
                q = q.Where(j => j.Title.ToLower().Contains(qLower) || j.Description.ToLower().Contains(qLower));
            }
            if (req.LocationId.HasValue) q = q.Where(j => j.LocationId == req.LocationId.Value);
            if (req.DepartmentId.HasValue) q = q.Where(j => j.DepartmentId == req.DepartmentId.Value);

            var total = await q.CountAsync();
            var data = await q
                .OrderByDescending(j => j.PostedDate)
                .Skip((req.PageNo - 1) * req.PageSize)
                .Take(req.PageSize)
                .Select(j => new JobListItemEntity
                {
                    Id = j.Id,
                    Code = j.Code,
                    Title = j.Title,
                    Location = j.Location.Title,
                    Department = j.Department.Title,
                    PostedDate = j.PostedDate,
                    ClosingDate = j.ClosingDate
                })
                .ToListAsync();

            return new PagedResult<JobListItemEntity> { Total = total, Data = data };
        }
/*
        private readonly IJobRepository _repo;

        public JobBusinessLogic(IJobRepository repo)
        {
            _repo = repo;
        }

        public async Task<JobEntity> AddJob(AddjobEntity dto)
        {
            var job = new JobEntity
            {
                Title = dto.Title,
                Description = dto.Description,
                DepartmentId = dto.DepartmentId,
                LocationId = dto.LocationId,
                ClosingDate = dto.ClosingDate
            };

            return await _repo.AddJob(job);
        }

        public async Task<int> UpdateJob(int id, UpdateJobEntity updateJobEntity)
        {
            return await _repo.UpdateJob(id, updateJobEntity); 
        }

*/
    }
}
