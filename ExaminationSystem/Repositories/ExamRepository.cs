using System.Collections;
using ExaminationSystem.Data;
using ExaminationSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ExaminationSystem.Repositories
{
    public class ExamRepository
    {
        Context _context;
        public ExamRepository()
        {
            _context = new Context();
        }
        public async Task< IEnumerable<Exam>> GetAll()
        {
            var result = await _context.Exams.ToListAsync();
            return result;
        }
        public async Task<Exam> GetById(int id)
        {
            var result = await _context.Exams.FirstOrDefaultAsync(E => E.ID == id);
            return result;
        }
        public async Task<Exam> GetByIDWithTracking(int id)
        {
            var res = await _context.Exams.AsTracking().Where(c => c.ID == id).FirstOrDefaultAsync();
            return res;
        }
        public async Task Add(Exam exam)
        {
            _context.Exams.Add(exam);
            //await _context.SaveChangesAsync();
        }

        public async void Update(Exam exam)
        {
            _context.Update(exam);
            //await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var res = await GetByIDWithTracking(id);
            _context.Exams.Remove(res);
            //res.IsDeleted = true;

            //await _context.SaveChangesAsync();
        }

        public async Task SoftDelete(int id)
        {
            var res = await GetByIDWithTracking(id);
            res.IsDeleted = true;

            //await _context.SaveChangesAsync();
        }
        public async Task Save()
        {
             await _context.SaveChangesAsync();
        }
    }
}
