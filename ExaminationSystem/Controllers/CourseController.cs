using ExaminationSystem.Data;
using ExaminationSystem.DTOs.CourseDTOs;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories;
using ExaminationSystem.Response;
using ExaminationSystem.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ExaminationSystem.Controllers
{
    [Route("[controller]/[Action]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        Context _context;
        GeneralRepository<Course> _generalRepository;

        CourseService _courseService;
        public CourseController(CourseService courseService)
        {
            _context = new Context();
            _generalRepository = new GeneralRepository<Course>();

            _courseService = courseService;
        }  
        [HttpPost]
        public async Task<bool> Add( CourseAddDTO courseDTO)
        {
            await _courseService.Add(courseDTO);

            return true;
        }

        [HttpGet]
        public async Task<ApiResponse<object>> GetAll() // IQueryable and Serilization // IList For best practice
        {

            var res = await _courseService.GetAll();
            return new ApiResponse<object> { Success = true, Message = "Get Data Successfully", Data = res };
            //var res = _generalRepository.GetAll().Include(c => c.Exam);

            //_context.Courses.Include(c => c.Exam).Select(c => c.Name).ToList();

            //_context.Courses.Select(c => new
            //{
            //    c.Name,
            //    ExamName = c.Exam.Select(e => e.Name)
            //});

            //return res.ToList();
        }

        [HttpGet]
        public async Task<Course> GetByID(int id)
        {
            var res = await _generalRepository.GetByID(id);
            //var res = await _context.Courses
            //    .Where(c => c.ID == id && !c.IsDeleted)
            //    .FirstOrDefaultAsync();
            //.ConfigureAwait(true);

            // var crs = res.Result;
            // res.GetAwaiter().OnCompleted(() => Course res = res.Result); 


            return res;

        }
        [HttpDelete]
        public async Task<bool> DeleteCourse(int id)
        {
            var crs =  await _context.Courses.Where(c => c.ID == id).FirstOrDefaultAsync();
            _context.Courses.Remove(crs);
            await _context.SaveChangesAsync();
 
            return true;
        }
        [HttpDelete]
        public async Task<bool> DeleteCourseSoft(int id)
        {
            var crs = await _context.Courses.Where(c => c.ID == id).FirstOrDefaultAsync();
            crs.IsDeleted = true;

            _context.Entry(crs).State = EntityState.Modified;
            Console.WriteLine(_context.Entry(crs).State); 

            await _context.SaveChangesAsync();

            return true;
        }
        [HttpPut]
        public bool Update(Course course)
        {
            //_generalRepository.UpdateInclude(course, nameof(Course.Name), nameof(Course.Hours));
            return true;    
        }
    }
}
