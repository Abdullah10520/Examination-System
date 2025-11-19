namespace ExaminationSystem.Models
{
    public class User : BaseModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public UserRole Role { get; set; }

        // Relations
        public ICollection<Course> InstructorCourses { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; }
    }

    public enum UserRole
    {
        Instructor,
        Student
    }

}
