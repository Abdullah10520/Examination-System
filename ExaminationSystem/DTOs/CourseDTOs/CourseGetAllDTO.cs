using ExaminationSystem.DTOs.UserDTOs;

namespace ExaminationSystem.DTOs.CourseDTOs
{
    public class CourseGetAllDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public GetUserDTO Instructor { get; set; }
    }
}
