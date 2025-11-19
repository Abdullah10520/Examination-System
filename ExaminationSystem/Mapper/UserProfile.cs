using AutoMapper;
using ExaminationSystem.DTOs;
using ExaminationSystem.DTOs.UserDTOs;
using ExaminationSystem.Models;

namespace ExaminationSystem.Mapper
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<AddUserDTO, User>();
            CreateMap<User , GetUserDTO>();
            CreateMap<DeleteUserDTO,User>();
            CreateMap<UpdateUserDTO, User>();
        }
    }
}
