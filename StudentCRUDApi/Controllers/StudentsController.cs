using Microsoft.AspNetCore.Mvc;
using StudentCRUDApi.Models;
using StudentCRUDApi.Repository;

namespace StudentCRUDApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repo;

        public StudentsController(IStudentRepository repo)
        {
            _repo = repo;
        }

        // GET: api/students/all/1
        [HttpGet("all/{dummy}")] // dummy param for FromRoute usage
        public IActionResult GetAllStudents([FromRoute] int dummy)
        {
            return Ok(_repo.GetAllStudents());
        }

        // GET: api/students?id=1
        [HttpGet]
        public IActionResult GetStudentById([FromQuery] int id)
        {
            var student = _repo.GetStudentById(id);
            if (student == null)
                return NotFound("Student not found");
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent([FromBody] Student student)
        {
            _repo.AddStudent(student);
            return Ok("Student added successfully");
        }

        // PUT: api/students
        [HttpPut]
        public IActionResult UpdateStudent([FromBody] Student student)
        {
            _repo.UpdateStudent(student);
            return Ok("Student updated successfully");
        }

        // PATCH: api/students/{id}
        [HttpPatch("{id}")]
        public IActionResult UpdateCourse(int id, [FromBody] string course)
        {
            _repo.UpdateCourse(id, course);
            return Ok("Course updated successfully");
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            _repo.DeleteStudent(id);
            return Ok("Student deleted successfully");
        }
    }
}
