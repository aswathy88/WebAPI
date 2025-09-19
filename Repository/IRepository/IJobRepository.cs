using WebAPI.Models;

namespace WebAPI.Repository.IRepository
{
    public interface IJobRepository
    {
        Task<JobEntity> AddJob(JobEntity job);
        Task<int> UpdateJob(int id, UpdateJobEntity updateJobEntity);
    }
}
