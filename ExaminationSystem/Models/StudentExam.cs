namespace ExaminationSystem.Models
{
    public class StudentExam : BaseModel
    {
        public int StudentId { get; set; }
        public User Student { get; set; }

        public int ExamId { get; set; }
        public Exam Exam { get; set; }

        public int Score { get; set; }
        public DateTime SubmittedAt { get; set; }

        public ICollection<StudentAnswer> Answers { get; set; }
    }
}
