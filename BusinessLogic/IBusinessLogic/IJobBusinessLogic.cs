using WebAPI.Models;

namespace WebAPI.BusinessLogic.IBusinessLogic
{
   
    public interface IJobBusinessLogic
    {
        
        Task<int> AddJob(AddjobEntity ade);
        Task UpdateJob(int id, UpdateJobEntity updateJobEntity);
        Task<JobDetailEntity> GetByIdAsync(int id);
        Task<PagedResult<JobListItemEntity>> ListAsync(JobListRequestEntity req);
       
    }
}
