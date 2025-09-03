using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestOData.Data;
using TestOData.Models;

namespace TestOData.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Tags("Students REST API")]
    public class ApiStudentsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public ApiStudentsController(SchoolContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all students with optional pagination, search, and grade inclusion
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents(
            [FromQuery] int? page = null,
            [FromQuery] int? pageSize = null,
            [FromQuery] string? search = null,
            [FromQuery] bool includeGrades = false)
        {
            var query = _context.Students.AsQueryable();

            // Search functionality
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.FirstName.Contains(search) || 
                                        s.LastName.Contains(search) || 
                                        s.Email.Contains(search));
            }

            // Include grades if requested
            if (includeGrades)
            {
                query = query.Include(s => s.Grades).ThenInclude(g => g.Course);
            }

            // Pagination
            if (page.HasValue && pageSize.HasValue)
            {
                var skip = (page.Value - 1) * pageSize.Value;
                query = query.Skip(skip).Take(pageSize.Value);
            }

            return await query.ToListAsync();
        }

        /// <summary>
        /// Get a specific student by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(int id, [FromQuery] bool includeGrades = false)
        {
            var query = _context.Students.AsQueryable();
            
            if (includeGrades)
            {
                query = query.Include(s => s.Grades).ThenInclude(g => g.Course);
            }

            var student = await query.FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return student;
        }

        /// <summary>
        /// Get all grades for a specific student
        /// </summary>
        [HttpGet("{id}/grades")]
        public async Task<ActionResult<IEnumerable<Grade>>> GetStudentGrades(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            var grades = await _context.Grades
                .Where(g => g.StudentId == id)
                .Include(g => g.Course)
                .ToListAsync();

            return grades;
        }

        /// <summary>
        /// Get student's GPA and grade statistics
        /// </summary>
        [HttpGet("{id}/stats")]
        public async Task<ActionResult<object>> GetStudentStats(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            var grades = await _context.Grades
                .Where(g => g.StudentId == id)
                .Include(g => g.Course)
                .ToListAsync();

            if (!grades.Any())
            {
                return Ok(new { StudentId = id, TotalGrades = 0, GPA = 0.0 });
            }

            var stats = new
            {
                StudentId = id,
                StudentName = $"{student.FirstName} {student.LastName}",
                TotalGrades = grades.Count,
                GPA = Math.Round(grades.Average(g => g.GradeValue), 2),
                HighestGrade = grades.Max(g => g.GradeValue),
                LowestGrade = grades.Min(g => g.GradeValue),
                TotalCredits = grades.Sum(g => g.Course.Credits),
                CourseBreakdown = grades.Select(g => new
                {
                    CourseCode = g.Course.CourseCode,
                    CourseName = g.Course.Title,
                    Grade = g.GradeValue,
                    LetterGrade = g.LetterGrade,
                    Credits = g.Course.Credits
                })
            };

            return Ok(stats);
        }

        /// <summary>
        /// Create a new student
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Student>> PostStudent(Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if email already exists
            if (await _context.Students.AnyAsync(s => s.Email == student.Email))
            {
                return Conflict($"Student with email '{student.Email}' already exists.");
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStudent", new { id = student.Id }, student);
        }

        /// <summary>
        /// Update an existing student
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }

            // Check if email already exists for another student
            if (await _context.Students.AnyAsync(s => s.Email == student.Email && s.Id != id))
            {
                return Conflict($"Student with email '{student.Email}' already exists.");
            }

            _context.Entry(student).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        /// <summary>
        /// Delete a student
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Get total count of students
        /// </summary>
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetStudentsCount()
        {
            return await _context.Students.CountAsync();
        }

        /// <summary>
        /// Search students by name or email
        /// </summary>
        [HttpGet("search/{term}")]
        public async Task<ActionResult<IEnumerable<Student>>> SearchStudents(string term)
        {
            var students = await _context.Students
                .Where(s => s.FirstName.Contains(term) || 
                           s.LastName.Contains(term) || 
                           s.Email.Contains(term))
                .ToListAsync();

            return students;
        }

        /// <summary>
        /// Get students enrolled after a specific date
        /// </summary>
        [HttpGet("enrolled-after/{date}")]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudentsEnrolledAfter(DateTime date)
        {
            var students = await _context.Students
                .Where(s => s.EnrollmentDate >= date)
                .OrderBy(s => s.EnrollmentDate)
                .ToListAsync();

            return students;
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}
