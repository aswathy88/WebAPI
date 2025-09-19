using WebAPI.DBContext;
using WebAPI.Models;
using WebAPI.Repository.IRepository;

namespace WebAPI.Repository
{/*
    public class JobRepository : IJobRepository
    {
        private readonly AppDbContext _context;

        public JobRepository(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<JobEntity> AddJob(JobEntity jobEntity)
        {
            _context.Jobs.Add(jobEntity);
            await _context.SaveChangesAsync();
            return job;
        }
        public async Task<int> UpdateJob(int id, UpdateJobEntity updateJobEntity)
        {
            int result = 0;
            // Retrieve the existing record 
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                throw new KeyNotFoundException($"Job with id {id} not found.");

            // Update fields
            job.Title = updateJobEntity.Title?.Trim();
            job.Description = updateJobEntity.Description;
            job.LocationId = updateJobEntity.LocationId;
            job.DepartmentId = updateJobEntity.DepartmentId;
            job.ClosingDate = (DateTime)updateJobEntity.ClosingDate;

            _context.Jobs.Update(job);
            result = await _context.SaveChangesAsync();
            return result;

        }
    
        */

    }
