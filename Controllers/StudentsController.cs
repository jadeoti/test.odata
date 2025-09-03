using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using TestOData.Data;
using TestOData.Models;

namespace TestOData.Controllers
{
    public class StudentsController : ODataController
    {
        private readonly SchoolContext _context;

        public StudentsController(SchoolContext context)
        {
            _context = context;
        }

        [EnableQuery]
        public IQueryable<Student> Get()
        {
            return _context.Students.Include(s => s.Grades);
        }

        [EnableQuery]
        public async Task<IActionResult> Get(int key)
        {
            var student = await _context.Students
                .Include(s => s.Grades)
                .ThenInclude(g => g.Course)
                .FirstOrDefaultAsync(s => s.Id == key);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        public async Task<IActionResult> Post([FromBody] Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return Created(student);
        }

        public async Task<IActionResult> Put(int key, [FromBody] Student student)
        {
            if (key != student.Id)
            {
                return BadRequest();
            }

            _context.Entry(student).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(key))
                {
                    return NotFound();
                }
                throw;
            }

            return Updated(student);
        }

        public async Task<IActionResult> Delete(int key)
        {
            var student = await _context.Students.FindAsync(key);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(s => s.Id == id);
        }
    }
}
