using AutoMapper;
using Moq;
using WebAPI.BusinessLogic;
using WebAPI.BusinessLogic.IBusinessLogic;
using WebAPI.DBContext;
using WebAPI.Models;
using WebAPI.Repository.IRepository;
using Xunit;

namespace WebAPI.UnitTestCases.BusinessLogicUT
{
    public class JobBusinessLogicUT
    {
        private readonly Mock<IUnitOfWork> _uowMock;
        private readonly IMapper _mapper;
        public JobBusinessLogicUT()
        {
            _uowMock = new Mock<IUnitOfWork>();
          //  MapperConfiguration config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            //_mapper = config.CreateMapper();
        }

        [Fact]
        public async Task CreateAsync_Should_Add_Job_And_Return_Id()
        {
            var jobsRepoMock = new Mock<IRepository<Job>>();
            jobsRepoMock.Setup(r => r.AddAsync(It.IsAny<Job>())).Returns(Task.CompletedTask)
                        .Callback<Job>(j => j.Id = 123); 
            _uowMock.Setup(u => u.Jobs).Returns(jobsRepoMock.Object);
            _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var service = new JobBusinessLogic(_uowMock.Object, _mapper);
            var dto = new AddjobEntity { Title = "Dev", Description = "desc", DepartmentId = 1, LocationId = 2 };

            // act
            var id = await service.AddJob(dto);

            // assert
          
            jobsRepoMock.Verify(r => r.AddAsync(It.IsAny<Job>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }
}

