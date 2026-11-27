using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;

namespace StudentApi.Controllers;

// StudentsController - REST API for student records.
// [ApiController] enables automatic model validation and binding.
// Route: api/students (all endpoints below are relative to this).
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    // In-memory store seeded with 4 sample students (lab purpose).
    private static readonly List<Student> _students = new()
    {
        new Student { Id = 1, Name = "Hamid Hussain",
            EnrolmentNo = "92400103509", Branch = "Computer Engineering",
            Semester = 5, Email = "hamid@example.com" },
        new Student { Id = 2, Name = "Rahul Verma",
            EnrolmentNo = "92400103401", Branch = "Computer Engineering",
            Semester = 5, Email = "rahul@example.com" },
        new Student { Id = 3, Name = "Priya Patel",
            EnrolmentNo = "92400103402", Branch = "Computer Engineering",
            Semester = 5, Email = "priya@example.com" },
        new Student { Id = 4, Name = "Amit Kumar",
            EnrolmentNo = "92400103403", Branch = "Computer Engineering",
            Semester = 5, Email = "amit@example.com" }
    };
    private static int _nextId = 5;

    // GET api/students - returns all students (200 OK)
    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAll()
    {
        return Ok(_students);
    }

    // GET api/students/1 - returns one student by id (200 OK or 404)
    [HttpGet("{id}")]
    public ActionResult<Student> GetById(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null)
            return NotFound(new { message = $"Student with id {id} not found." });
        return Ok(student);
    }

    // POST api/students - creates a new student (201 Created).
    // [ApiController] returns 400 automatically if the model is invalid.
    [HttpPost]
    public ActionResult<Student> Create(Student student)
    {
        student.Id = _nextId++;
        _students.Add(student);
        return CreatedAtAction(nameof(GetById),
            new { id = student.Id }, student);
    }

    // PUT api/students/1 - updates an existing student (204 No Content).
    [HttpPut("{id}")]
    public IActionResult Update(int id, Student updated)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null)
            return NotFound(new { message = $"Student with id {id} not found." });

        student.Name = updated.Name;
        student.EnrolmentNo = updated.EnrolmentNo;
        student.Branch = updated.Branch;
        student.Semester = updated.Semester;
        student.Email = updated.Email;
        return NoContent();
    }

    // DELETE api/students/1 - deletes a student (204 No Content).
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null)
            return NotFound(new { message = $"Student with id {id} not found." });

        _students.Remove(student);
        return NoContent();
    }
}
