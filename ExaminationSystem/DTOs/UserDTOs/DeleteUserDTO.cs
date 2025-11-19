using ExaminationSystem.Models;

namespace ExaminationSystem.DTOs
{
    public class DeleteUserDTO
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public UserRole Role { get; set; }
    }
}
