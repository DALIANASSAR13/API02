using CoursesAPI.Data;
using CoursesAPI.Dtos;
using CoursesAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoursesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            List<Department> Depts = _context.Departments.ToList();
            return Ok(Depts);
        }

        [HttpPost]
        public IActionResult Add(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
            return Created("", department);
        }

        // Way 1: Using Customize Serialization Options (IgnoreCycles + Include)
        // GET: /api/Department/CountSerialization
        // Way 1: Using Customize Serialization Options
        [HttpGet("CountSerialization")]
        public IActionResult GetDeptDetailsSerialization()
        {
            var Depts = _context.Departments
                .Include(D => D.Courses)
                .Select(D => new
                {
                    DeptName = D.Name,
                    DeptCoursesCount = D.Courses != null ? D.Courses.Count : 0
                })
                .ToList();

            return Ok(Depts);
        }

        // Way 2: Using DTO
        [HttpGet("CountDTO")]
        public IActionResult GetDeptDetailsDTO()
        {
            List<Department> Depts = _context.Departments
                .Include(D => D.Courses)
                .ToList();

            List<DeptCoursesCountDTO> DepCourses = new List<DeptCoursesCountDTO>();
            foreach (var item in Depts)
            {
                DeptCoursesCountDTO deptCoursesCountDTO = new DeptCoursesCountDTO()
                {
                    DeptName = item.Name,
                    DeptCoursesCount = item.Courses?.Count ?? 0
                };
                DepCourses.Add(deptCoursesCountDTO);
            }
            return Ok(DepCourses);
        }
    }
}