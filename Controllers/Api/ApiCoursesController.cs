using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestOData.Data;
using TestOData.Models;

namespace TestOData.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Tags("Courses REST API")]
    public class ApiCoursesController : ControllerBase
    {
        private readonly SchoolContext _context;

        public ApiCoursesController(SchoolContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all courses with optional pagination, search, and grade inclusion
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetCourses(
            [FromQuery] int? page = null,
            [FromQuery] int? pageSize = null,
            [FromQuery] string? search = null,
            [FromQuery] int? minCredits = null,
            [FromQuery] bool includeGrades = false)
        {
            var query = _context.Courses.AsQueryable();

            // Search functionality
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.Title.Contains(search) || 
                                        c.Description.Contains(search) || 
                                        c.CourseCode.Contains(search));
            }

            // Filter by minimum credits
            if (minCredits.HasValue)
            {
                query = query.Where(c => c.Credits >= minCredits.Value);
            }

            // Include grades if requested
            if (includeGrades)
            {
                query = query.Include(c => c.Grades).ThenInclude(g => g.Student);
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
        /// Get a specific course by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourse(int id, [FromQuery] bool includeGrades = false)
        {
            var query = _context.Courses.AsQueryable();
            
            if (includeGrades)
            {
                query = query.Include(c => c.Grades).ThenInclude(g => g.Student);
            }

            var course = await query.FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            return course;
        }

        /// <summary>
        /// Get a course by its course code
        /// </summary>
        [HttpGet("code/{courseCode}")]
        public async Task<ActionResult<Course>> GetCourseByCode(string courseCode, [FromQuery] bool includeGrades = false)
        {
            var query = _context.Courses.AsQueryable();
            
            if (includeGrades)
            {
                query = query.Include(c => c.Grades).ThenInclude(g => g.Student);
            }

            var course = await query.FirstOrDefaultAsync(c => c.CourseCode == courseCode);

            if (course == null)
            {
                return NotFound($"Course with code '{courseCode}' not found.");
            }

            return course;
        }

        /// <summary>
        /// Get all students enrolled in a specific course
        /// </summary>
        [HttpGet("{id}/students")]
        public async Task<ActionResult<IEnumerable<Student>>> GetCourseStudents(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            var students = await _context.Grades
                .Where(g => g.CourseId == id)
                .Include(g => g.Student)
                .Select(g => g.Student)
                .Distinct()
                .ToListAsync();

            return students;
        }

        /// <summary>
        /// Get all students enrolled in a course by course code
        /// </summary>
        [HttpGet("code/{courseCode}/students")]
        public async Task<ActionResult<IEnumerable<Student>>> GetCourseStudentsByCode(string courseCode)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseCode == courseCode);
            if (course == null)
            {
                return NotFound($"Course with code '{courseCode}' not found.");
            }

            var students = await _context.Grades
                .Where(g => g.CourseId == course.Id)
                .Include(g => g.Student)
                .Select(g => g.Student)
                .Distinct()
                .ToListAsync();

            return students;
        }

        /// <summary>
        /// Get all grades for a specific course
        /// </summary>
        [HttpGet("{id}/grades")]
        public async Task<ActionResult<IEnumerable<Grade>>> GetCourseGrades(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            var grades = await _context.Grades
                .Where(g => g.CourseId == id)
                .Include(g => g.Student)
                .ToListAsync();

            return grades;
        }

        /// <summary>
        /// Get course statistics including grade distribution
        /// </summary>
        [HttpGet("code/{courseCode}/stats")]
        public async Task<ActionResult<object>> GetCourseStats(string courseCode)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseCode == courseCode);
            if (course == null)
            {
                return NotFound($"Course with code '{courseCode}' not found.");
            }

            var grades = await _context.Grades
                .Where(g => g.CourseId == course.Id)
                .Include(g => g.Student)
                .ToListAsync();

            if (!grades.Any())
            {
                return Ok(new { 
                    CourseCode = courseCode, 
                    CourseName = course.Title,
                    TotalStudents = 0, 
                    AverageGrade = 0.0 
                });
            }

            var stats = new
            {
                CourseCode = courseCode,
                CourseName = course.Title,
                Credits = course.Credits,
                TotalStudents = grades.Count,
                AverageGrade = Math.Round(grades.Average(g => g.GradeValue), 2),
                HighestGrade = grades.Max(g => g.GradeValue),
                LowestGrade = grades.Min(g => g.GradeValue),
                GradeDistribution = grades.GroupBy(g => g.LetterGrade)
                    .Select(group => new { 
                        LetterGrade = group.Key, 
                        Count = group.Count(),
                        Percentage = Math.Round((double)group.Count() / grades.Count * 100, 1)
                    })
                    .OrderBy(x => x.LetterGrade),
                StudentGrades = grades.Select(g => new
                {
                    StudentName = $"{g.Student.FirstName} {g.Student.LastName}",
                    Grade = g.GradeValue,
                    LetterGrade = g.LetterGrade,
                    DateAssigned = g.DateAssigned
                }).OrderByDescending(x => x.Grade)
            };

            return Ok(stats);
        }

        /// <summary>
        /// Create a new course
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Course>> PostCourse(Course course)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if CourseCode already exists
            if (await _context.Courses.AnyAsync(c => c.CourseCode == course.CourseCode))
            {
                return Conflict($"Course with code '{course.CourseCode}' already exists.");
            }

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCourse", new { id = course.Id }, course);
        }

        /// <summary>
        /// Update an existing course
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCourse(int id, Course course)
        {
            if (id != course.Id)
            {
                return BadRequest();
            }

            // Check if CourseCode already exists for another course
            if (await _context.Courses.AnyAsync(c => c.CourseCode == course.CourseCode && c.Id != id))
            {
                return Conflict($"Course with code '{course.CourseCode}' already exists.");
            }

            _context.Entry(course).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseExists(id))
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
        /// Delete a course
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Get total count of courses
        /// </summary>
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetCoursesCount()
        {
            return await _context.Courses.CountAsync();
        }

        /// <summary>
        /// Search courses by course code pattern
        /// </summary>
        [HttpGet("search/code/{pattern}")]
        public async Task<ActionResult<IEnumerable<Course>>> SearchCoursesByCode(string pattern)
        {
            var courses = await _context.Courses
                .Where(c => c.CourseCode.Contains(pattern))
                .ToListAsync();

            return courses;
        }

        /// <summary>
        /// Get courses with minimum credit requirement
        /// </summary>
        [HttpGet("credits/{minCredits}")]
        public async Task<ActionResult<IEnumerable<Course>>> GetCoursesByMinCredits(int minCredits)
        {
            var courses = await _context.Courses
                .Where(c => c.Credits >= minCredits)
                .OrderByDescending(c => c.Credits)
                .ToListAsync();

            return courses;
        }

        /// <summary>
        /// Get courses starting with specific prefix
        /// </summary>
        [HttpGet("prefix/{prefix}")]
        public async Task<ActionResult<IEnumerable<Course>>> GetCoursesByPrefix(string prefix)
        {
            var courses = await _context.Courses
                .Where(c => c.CourseCode.StartsWith(prefix.ToUpper()))
                .OrderBy(c => c.CourseCode)
                .ToListAsync();

            return courses;
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.Id == id);
        }
    }
}
