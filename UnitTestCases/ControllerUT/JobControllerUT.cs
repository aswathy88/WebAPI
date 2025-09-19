using WebAPI.BusinessLogic.IBusinessLogic;
using WebAPI.Controllers;
using WebAPI.Models;
using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.UnitTestCases.ControllerUT
{
    public class JobControllerUT
    {
        [Fact]
        public async Task Add_Update_With_Location()
        {
            var jobServiceMock = new Mock<IJobBusinessLogic>();
            jobServiceMock.Setup(s => s.AddJob(It.IsAny<AddjobEntity>())).ReturnsAsync(1055);

            var controller = new JobController(jobServiceMock.Object, Mock.Of<ILogger<JobController>>());

            var dto = new AddjobEntity { Title = "Software Developer", Description = "...", DepartmentId = 1, LocationId = 1 };

            var result = await controller.AddJob(dto) as CreatedResult;

            Assert.NotNull(result);
            Assert.True(result.StatusCode == StatusCodes.Status201Created);
            // Also confirm location header contains id
            Assert.Contains("1055", result.Location.ToString());
        }
    }
}

