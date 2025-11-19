namespace ExaminationSystem.Models
{
    public class Course : BaseModel
    {
        //public int ID { get; set; }
        //public string Name { get; set; }
        //public int Hours { get; set; }
        //public bool IsDeleted { get; set; } = false;
        //public ICollection<Exam> Exam { get; set; }

        public string Name { get; set; }

        public int InstructorId { get; set; }
        public User Instructor { get; set; }

        public ICollection<StudentCourse> StudentCourses { get; set; }
        public ICollection<Exam> Exams { get; set; }
 

    }
}
