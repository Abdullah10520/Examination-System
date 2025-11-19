namespace ExaminationSystem.Models
{
    public class Question : BaseModel
    {
        public string Text { get; set; }

        public QuestionLevel Level { get; set; }

        public ICollection<Choice> Choices { get; set; }
        public ICollection<ExamQuestion> ExamQuestions { get; set; }
    }

    public enum QuestionLevel
    {
        Simple,
        Medium,
        Hard
    }

}
