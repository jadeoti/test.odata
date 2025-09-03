using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using TestOData.Data;
using TestOData.Models;

namespace TestOData.Controllers
{
    public class CoursesController : ODataController
    {
        private readonly SchoolContext _context;

        public CoursesController(SchoolContext context)
        {
            _context = context;
        }

        [EnableQuery]
        public IQueryable<Course> Get()
        {
            return _context.Courses.Include(c => c.Grades);
        }

        [EnableQuery]
        public async Task<IActionResult> Get(int key)
        {
            var course = await _context.Courses
                .Include(c => c.Grades)
                .ThenInclude(g => g.Student)
                .FirstOrDefaultAsync(c => c.Id == key);

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        public async Task<IActionResult> Post([FromBody] Course course)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return Created(course);
        }

        public async Task<IActionResult> Put(int key, [FromBody] Course course)
        {
            if (key != course.Id)
            {
                return BadRequest();
            }

            _context.Entry(course).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseExists(key))
                {
                    return NotFound();
                }
                throw;
            }

            return Updated(course);
        }

        public async Task<IActionResult> Delete(int key)
        {
            var course = await _context.Courses.FindAsync(key);
            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(c => c.Id == id);
        }
    }
}
