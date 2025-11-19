using ExaminationSystem.Data;
using ExaminationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repositories
{
    public class ChoiceRepository : GeneralRepository<Choice>
    {
        Context _context;
        public ChoiceRepository()
        {
            _context = new Context();
        }
        public async Task<IQueryable<Choice>> GetByQuestion(int questionId)
        {
            
            var res = _context.Choices.Where(c => c.QuestionId == questionId);
            return res;
        }
    }
}
