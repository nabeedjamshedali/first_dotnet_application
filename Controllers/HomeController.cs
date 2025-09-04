using Microsoft.AspNetCore.Mvc;
using first_dotnet_application.Repository;
using first_dotnet_application.Models;

namespace first_dotnet_application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly IStudent _studentrepository;

        public HomeController(IStudent studentrepository)
        {
            _studentrepository = studentrepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return Ok("Hello, World!");
        }

        [HttpGet("students")]
        public IActionResult GetAllStudents()
        {
            var students = _studentrepository.GetAllStudents();
            return Ok(students);
        }

        [HttpGet("students/{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _studentrepository.GetStudentById(id);
            if (student == null)
                return NotFound($"Student with ID {id} not found.");

            return Ok(student);
        }

        [HttpPost("students")]
        public IActionResult AddStudent([FromBody] StudentModel student)
        {
            if (student == null)
                return BadRequest("Student data is null.");
            _studentrepository.AddStudent(student);
            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }
    }
}
