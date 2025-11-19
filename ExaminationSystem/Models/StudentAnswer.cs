namespace ExaminationSystem.Models
{
    public class StudentAnswer
    {
        public int Id { get; set; }
        public int StudentExamId { get; set; }
        public StudentExam StudentExam { get; set; }

        public int QuestionId { get; set; }
        public Question Question { get; set; }

        public int ChoiceId { get; set; }
        public Choice Choice { get; set; }

    }
}
