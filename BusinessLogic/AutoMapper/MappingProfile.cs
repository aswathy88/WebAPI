using WebAPI.DBContext;
using static System.Runtime.InteropServices.JavaScript.JSType;
using AutoMapper;
using WebAPI.Models;

namespace WebAPI.BusinessLogic.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Job, JobDetailEntity>();
            CreateMap<Location, LocationEntity>();
            CreateMap<Department, DepartmentEntity>();
        }
    }
}
