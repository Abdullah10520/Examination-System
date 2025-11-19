using AutoMapper;
using ExaminationSystem.DTOs.CourseDTOs;
using ExaminationSystem.Models;

namespace ExaminationSystem.Mapper
{
    public class CourseProfile : Profile
    {
        public CourseProfile() 
        {
            CreateMap<CourseAddDTO, Course>();
            CreateMap<Course, CourseGetAllDTO>();
        }
    }
}
