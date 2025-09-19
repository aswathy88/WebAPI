using Castle.Core.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.BusinessLogic.IBusinessLogic;
using WebAPI.Models;
namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly IJobBusinessLogic jobBusinessLogic;
        private readonly ILogger<JobController> _logger;

        public JobController(IJobBusinessLogic jobService, ILogger<JobController> logger)
        {
            jobBusinessLogic = jobService;
            _logger = logger;
        }


        [HttpPost]
        public async Task<IActionResult> AddJob([FromBody] AddjobEntity addjobEntity)
        {

            if (addjobEntity == null)
                return BadRequest("Job data is required");
            try
            {

                var jobId = await jobBusinessLogic.AddJob(addjobEntity);

                return Created($"http://localhost/api/v1/jobs/{jobId}", null);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateJob(int id, [FromBody] UpdateJobEntity updateJobEntity)
        {
            if (updateJobEntity == null)
                return BadRequest("Job data is required");
            else
            {
                //Record exist case validation,if not exist then return not found 
            }
            try
            {
                await jobBusinessLogic.UpdateJob(id, updateJobEntity);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <=0)
                return BadRequest("Invalid data");
            try
            {
                var job = await jobBusinessLogic.GetByIdAsync(id);
                if (job == null) return NotFound();
                return Ok(job);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost("list")]
        public async Task<IActionResult> List([FromBody] JobListRequestEntity req)
        {
            if (req == null)
                return BadRequest("Job data is required");
            else
            {
                //Record exist case validation,if not exist then return not found 
            }
            try
            {
                var result = await jobBusinessLogic.ListAsync(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
    
}
