using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExaminationSystem.Data;
using ExaminationSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ExaminationSystem.Repositories
{
    public class CourseRepository : GeneralRepository<Course>
    {
        Context _context;
        public CourseRepository()
        {
            _context = new Context();
        }

        public async Task<IQueryable<Course>> GetAll()
        {
            var res = _context.Courses ; //.Include(c=>c.Instructor);
            return res;
        }
        public async Task<Course> GetByID(int id)
        {
            var res = await _context.Courses.Where(c => c.ID == id).FirstOrDefaultAsync();
            return res;
        }
        public async Task<Course> GetByIDWithTracking(int id)
        {
            var res = await _context.Courses.AsTracking().Where(c => c.ID == id).FirstOrDefaultAsync();
            return res;
        }
        public async Task Add(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
        }
        public async void Update(Course course)
        {
            _context.Update(course);
            await _context.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var res = await GetByIDWithTracking(id);
            res.IsDeleted = true;   

            await _context.SaveChangesAsync();
        }
    }
}
