using AutoMapper;
using TaskProject.DTO;
using TaskProject.Models;

namespace TaskProject.Services
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            CreateMap<CreateTaskDto, TaskItem>();
            CreateMap<TaskItem, TaskResponseDto>();
        }

    }
}
