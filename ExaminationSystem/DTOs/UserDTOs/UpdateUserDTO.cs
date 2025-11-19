using ExaminationSystem.Models;

namespace ExaminationSystem.DTOs.UserDTOs
{
    public class UpdateUserDTO
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsDeleted { get; set; } = false;
        public UserRole Role { get; set; }
    }
}
