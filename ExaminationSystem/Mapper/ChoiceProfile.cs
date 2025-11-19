using AutoMapper;
using ExaminationSystem.DTOs.ChoiceDTOs;
using ExaminationSystem.Models;

namespace ExaminationSystem.Mapper
{
    public class ChoiceProfile : Profile
    {
        public ChoiceProfile()
        {
            CreateMap<AddChoiceDTO, Choice>();
            CreateMap<Choice, GetAllChoicesDTO>();
            CreateMap< UpdateChoiceDTO, Choice>();


        }
    }
}
