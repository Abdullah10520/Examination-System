using ExaminationSystem.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ExaminationSystem.Models;

using System.Threading.Tasks;

namespace ExaminationSystem.Controllers
{
    [Route("[controller]/[Action]")]
    [ApiController]
    public class ExamController : ControllerBase
    {
        ExamRepository examRepository;

        public ExamController()
        {
            examRepository = new ExamRepository();
        }

        [HttpPost]
        public async Task<bool> Add(Exam exam)
        {
            await examRepository.Add(exam);
            await examRepository.Save();

            return true;
        }
        [HttpGet]
        public IEnumerable<Exam> GetAll() // IQueryable and Serilization // IList For best practice
        {
            var res = examRepository.GetAll().Result;

            return res ;
        }
        [HttpGet]
        public async Task<Exam> GetByID(int id)
        {
            var result = await examRepository.GetById(id);
            return result;

        }
        [HttpDelete]
        public async Task<bool> DeleteCourse(int id)
        {
            await examRepository.Delete(id);
            await examRepository.Save();
            return true;
        }
        [HttpDelete]
        public async Task<bool> DeleteCourseSoft(int id)
        {
            await examRepository.SoftDelete(id);
            await examRepository.Save();

            return true;
        }
        [HttpPut]
        public async Task<bool> Update(Exam exam)
        {
            examRepository.Update(exam);
            return true;

        }



    }
}
