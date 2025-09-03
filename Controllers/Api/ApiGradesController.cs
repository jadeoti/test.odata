using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestOData.Data;
using TestOData.Models;

namespace TestOData.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Tags("Grades REST API")]
    public class ApiGradesController : ControllerBase
    {
        private readonly SchoolContext _context;

        public ApiGradesController(SchoolContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all grades with optional filtering and pagination
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Grade>>> GetGrades(
            [FromQuery] int? page = null,
            [FromQuery] int? pageSize = null,
            [FromQuery] int? studentId = null,
            [FromQuery] int? courseId = null,
            [FromQuery] string? courseCode = null,
            [FromQuery] decimal? minGrade = null,
            [FromQuery] string? letterGrade = null,
            [FromQuery] bool includeDetails = false)
        {
            var query = _context.Grades.AsQueryable();

            // Filter by student
            if (studentId.HasValue)
            {
                query = query.Where(g => g.StudentId == studentId.Value);
            }

            // Filter by course ID
            if (courseId.HasValue)
            {
                query = query.Where(g => g.CourseId == courseId.Value);
            }

            // Filter by course code
            if (!string.IsNullOrEmpty(courseCode))
            {
                query = query.Where(g => g.Course.CourseCode == courseCode);
            }

            // Filter by minimum grade
            if (minGrade.HasValue)
            {
                query = query.Where(g => g.GradeValue >= minGrade.Value);
            }

            // Filter by letter grade
            if (!string.IsNullOrEmpty(letterGrade))
            {
                query = query.Where(g => g.LetterGrade == letterGrade);
            }

            // Include details if requested
            if (includeDetails)
            {
                query = query.Include(g => g.Student).Include(g => g.Course);
            }

            // Pagination
            if (page.HasValue && pageSize.HasValue)
            {
                var skip = (page.Value - 1) * pageSize.Value;
                query = query.Skip(skip).Take(pageSize.Value);
            }

            return await query.OrderByDescending(g => g.DateAssigned).ToListAsync();
        }

        /// <summary>
        /// Get a specific grade by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Grade>> GetGrade(int id, [FromQuery] bool includeDetails = false)
        {
            var query = _context.Grades.AsQueryable();
            
            if (includeDetails)
            {
                query = query.Include(g => g.Student).Include(g => g.Course);
            }

            var grade = await query.FirstOrDefaultAsync(g => g.Id == id);

            if (grade == null)
            {
                return NotFound();
            }

            return grade;
        }

        /// <summary>
        /// Get all grades for a specific student
        /// </summary>
        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<IEnumerable<Grade>>> GetGradesByStudent(int studentId, [FromQuery] bool includeCourse = false)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null)
            {
                return NotFound("Student not found");
            }

            var query = _context.Grades.Where(g => g.StudentId == studentId);
            
            if (includeCourse)
            {
                query = query.Include(g => g.Course);
            }

            return await query.OrderByDescending(g => g.DateAssigned).ToListAsync();
        }

        /// <summary>
        /// Get all grades for a specific course
        /// </summary>
        [HttpGet("course/{courseId}")]
        public async Task<ActionResult<IEnumerable<Grade>>> GetGradesByCourse(int courseId, [FromQuery] bool includeStudent = false)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                return NotFound("Course not found");
            }

            var query = _context.Grades.Where(g => g.CourseId == courseId);
            
            if (includeStudent)
            {
                query = query.Include(g => g.Student);
            }

            return await query.OrderByDescending(g => g.GradeValue).ToListAsync();
        }

        /// <summary>
        /// Get all grades for a course by course code
        /// </summary>
        [HttpGet("course/code/{courseCode}")]
        public async Task<ActionResult<IEnumerable<Grade>>> GetGradesByCourseCode(string courseCode, [FromQuery] bool includeStudent = false)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseCode == courseCode);
            if (course == null)
            {
                return NotFound($"Course with code '{courseCode}' not found");
            }

            var query = _context.Grades.Where(g => g.CourseId == course.Id);
            
            if (includeStudent)
            {
                query = query.Include(g => g.Student);
            }

            return await query.OrderByDescending(g => g.GradeValue).ToListAsync();
        }

        /// <summary>
        /// Get specific grade for a student in a course by course code
        /// </summary>
        [HttpGet("student/{studentId}/course/code/{courseCode}")]
        public async Task<ActionResult<Grade>> GetGradeByStudentAndCourseCode(int studentId, string courseCode)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseCode == courseCode);
            if (course == null)
            {
                return NotFound("Course not found");
            }

            var grade = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Course)
                .FirstOrDefaultAsync(g => g.StudentId == studentId && g.CourseId == course.Id);

            if (grade == null)
            {
                return NotFound("Grade not found for this student-course combination");
            }

            return grade;
        }

        /// <summary>
        /// Get student grade statistics
        /// </summary>
        [HttpGet("stats/student/{studentId}")]
        public async Task<ActionResult<object>> GetStudentGradeStats(int studentId)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null)
            {
                return NotFound("Student not found");
            }

            var grades = await _context.Grades
                .Where(g => g.StudentId == studentId)
                .Include(g => g.Course)
                .ToListAsync();

            if (!grades.Any())
            {
                return Ok(new { 
                    StudentId = studentId, 
                    StudentName = $"{student.FirstName} {student.LastName}",
                    TotalGrades = 0, 
                    GPA = 0.0, 
                    TotalCredits = 0 
                });
            }

            var stats = new
            {
                StudentId = studentId,
                StudentName = $"{student.FirstName} {student.LastName}",
                Email = student.Email,
                EnrollmentDate = student.EnrollmentDate,
                TotalGrades = grades.Count,
                GPA = Math.Round(grades.Average(g => g.GradeValue), 2),
                WeightedGPA = Math.Round(
                    grades.Sum(g => g.GradeValue * g.Course.Credits) / grades.Sum(g => g.Course.Credits), 2),
                TotalCredits = grades.Sum(g => g.Course.Credits),
                HighestGrade = grades.Max(g => g.GradeValue),
                LowestGrade = grades.Min(g => g.GradeValue),
                GradeDistribution = grades.GroupBy(g => g.LetterGrade)
                    .Select(group => new { 
                        LetterGrade = group.Key, 
                        Count = group.Count() 
                    })
                    .OrderBy(x => x.LetterGrade),
                CourseGrades = grades.Select(g => new
                {
                    CourseCode = g.Course.CourseCode,
                    CourseName = g.Course.Title,
                    Credits = g.Course.Credits,
                    Grade = g.GradeValue,
                    LetterGrade = g.LetterGrade,
                    DateAssigned = g.DateAssigned
                }).OrderByDescending(x => x.DateAssigned)
            };

            return Ok(stats);
        }

        /// <summary>
        /// Get course grade statistics
        /// </summary>
        [HttpGet("stats/course/code/{courseCode}")]
        public async Task<ActionResult<object>> GetCourseGradeStats(string courseCode)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseCode == courseCode);
            if (course == null)
            {
                return NotFound($"Course with code '{courseCode}' not found");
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
                Description = course.Description,
                Credits = course.Credits,
                TotalStudents = grades.Count,
                AverageGrade = Math.Round(grades.Average(g => g.GradeValue), 2),
                HighestGrade = grades.Max(g => g.GradeValue),
                LowestGrade = grades.Min(g => g.GradeValue),
                PassRate = Math.Round(
                    (double)grades.Count(g => g.GradeValue >= 2.0m) / grades.Count * 100, 1),
                GradeDistribution = grades.GroupBy(g => g.LetterGrade)
                    .Select(group => new { 
                        LetterGrade = group.Key, 
                        Count = group.Count(),
                        Percentage = Math.Round((double)group.Count() / grades.Count * 100, 1)
                    })
                    .OrderBy(x => x.LetterGrade),
                StudentPerformance = grades.Select(g => new
                {
                    StudentName = $"{g.Student.FirstName} {g.Student.LastName}",
                    Email = g.Student.Email,
                    Grade = g.GradeValue,
                    LetterGrade = g.LetterGrade,
                    DateAssigned = g.DateAssigned
                }).OrderByDescending(x => x.Grade)
            };

            return Ok(stats);
        }

        /// <summary>
        /// Create a new grade
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Grade>> PostGrade(Grade grade)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate student exists
            if (!await _context.Students.AnyAsync(s => s.Id == grade.StudentId))
            {
                return BadRequest("Student does not exist");
            }

            // Validate course exists
            if (!await _context.Courses.AnyAsync(c => c.Id == grade.CourseId))
            {
                return BadRequest("Course does not exist");
            }

            // Check if grade already exists for this student-course combination
            if (await _context.Grades.AnyAsync(g => g.StudentId == grade.StudentId && g.CourseId == grade.CourseId))
            {
                return Conflict("Grade already exists for this student-course combination");
            }

            // Set date if not provided
            if (grade.DateAssigned == default)
            {
                grade.DateAssigned = DateTime.UtcNow;
            }

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetGrade", new { id = grade.Id }, grade);
        }

        /// <summary>
        /// Update an existing grade
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGrade(int id, Grade grade)
        {
            if (id != grade.Id)
            {
                return BadRequest();
            }

            // Validate student exists
            if (!await _context.Students.AnyAsync(s => s.Id == grade.StudentId))
            {
                return BadRequest("Student does not exist");
            }

            // Validate course exists
            if (!await _context.Courses.AnyAsync(c => c.Id == grade.CourseId))
            {
                return BadRequest("Course does not exist");
            }

            _context.Entry(grade).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GradeExists(id))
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
        /// Delete a grade
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGrade(int id)
        {
            var grade = await _context.Grades.FindAsync(id);
            if (grade == null)
            {
                return NotFound();
            }

            _context.Grades.Remove(grade);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Get total count of grades
        /// </summary>
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetGradesCount()
        {
            return await _context.Grades.CountAsync();
        }

        /// <summary>
        /// Get grades by letter grade
        /// </summary>
        [HttpGet("letter/{letterGrade}")]
        public async Task<ActionResult<IEnumerable<Grade>>> GetGradesByLetter(string letterGrade, [FromQuery] bool includeDetails = false)
        {
            var query = _context.Grades.Where(g => g.LetterGrade == letterGrade);
            
            if (includeDetails)
            {
                query = query.Include(g => g.Student).Include(g => g.Course);
            }

            return await query.OrderByDescending(g => g.DateAssigned).ToListAsync();
        }

        /// <summary>
        /// Get grades above a certain GPA threshold
        /// </summary>
        [HttpGet("above/{threshold:decimal}")]
        public async Task<ActionResult<IEnumerable<Grade>>> GetGradesAboveThreshold(decimal threshold, [FromQuery] bool includeDetails = false)
        {
            var query = _context.Grades.Where(g => g.GradeValue >= threshold);
            
            if (includeDetails)
            {
                query = query.Include(g => g.Student).Include(g => g.Course);
            }

            return await query.OrderByDescending(g => g.GradeValue).ToListAsync();
        }

        /// <summary>
        /// Get recent grades within specified days
        /// </summary>
        [HttpGet("recent/{days:int}")]
        public async Task<ActionResult<IEnumerable<Grade>>> GetRecentGrades(int days, [FromQuery] bool includeDetails = false)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);
            var query = _context.Grades.Where(g => g.DateAssigned >= cutoffDate);
            
            if (includeDetails)
            {
                query = query.Include(g => g.Student).Include(g => g.Course);
            }

            return await query.OrderByDescending(g => g.DateAssigned).ToListAsync();
        }

        private bool GradeExists(int id)
        {
            return _context.Grades.Any(e => e.Id == id);
        }
    }
}
