using ExaminationSystem.Data;
using ExaminationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repositories
{
    public class UserRepository : GeneralRepository<User>
    {
        Context _context;
        public UserRepository()
        {
            _context = new Context();
        }
        public async Task<IEnumerable<User>> GetByRole(UserRole role)
        {
            return _context.Users.Where(u => u.Role == role && !u.IsDeleted);   
        }
    }
}
