using Microsoft.AspNetCore.Mvc;
using StudentApp.Models;
using StudentApp.Repository;

namespace StudentApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _repo;

        public AuthController(IUserRepository repo)
        {
            _repo = repo;
        }

        // ---------------- USER ----------------

        [HttpPost("signup")]
        public IActionResult SignUp(User user)
        {
            if (_repo.EmailExists(user.Email))
                return BadRequest("Email already exists");

            _repo.Add(user);
            _repo.Save();

            return Ok(user);
        }

        [HttpPost("login")]
        public IActionResult Login(User login)
        {
            var user = _repo.Login(login.Email, login.Password);
            if (user == null)
                return Unauthorized("Invalid credentials");

            return Ok(user);
        }

        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("user/{id}")]
        public IActionResult GetUserWithStudents(int id)
        {
            var user = _repo.GetUserWithStudents(id);
            if (user == null) return NotFound();

            var userDto = new User
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                Students = user.Students.Select(s => new Student
                {
                    StudentId = s.StudentId,
                    Name = s.Name,
                    Age = s.Age
                }).ToList()
            };

            return Ok(userDto);
        }


        // ---------------- STUDENT ----------------

        [HttpPost("user/{userId}/student")]
        public IActionResult AddStudent(int userId, Student student)
        {
            var user = _repo.GetUserWithStudents(userId);
            if (user == null)
                return NotFound("User not found");

            student.UserId = userId;
            user.Students.Add(student);

            _repo.Save();
            return Ok("Student Added");
        }

        [HttpPut("user/{userId}/student/{studentId}")]
        public IActionResult UpdateStudent(int userId, int studentId, Student student)
        {
            var user = _repo.GetUserWithStudents(userId);
            if (user == null)
                return NotFound("User not found");

            var existing = user.Students.FirstOrDefault(s => s.StudentId == studentId);
            if (existing == null)
                return NotFound("Student not found");

            existing.Name = student.Name;
            existing.Age = student.Age;

            _repo.Save();
            return Ok("Student Updated");
        }

        [HttpDelete("user/{userId}/student/{studentId}")]
        public IActionResult DeleteStudent(int userId, int studentId)
        {
            var user = _repo.GetUserWithStudents(userId);
            if (user == null)
                return NotFound("User not found");

            var student = user.Students.FirstOrDefault(s => s.StudentId == studentId);
            if (student == null)
                return NotFound("Student not found");

            user.Students.Remove(student);
            _repo.Save();

            return Ok("Student Deleted");
        }
      
    }
}
