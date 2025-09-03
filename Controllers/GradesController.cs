using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using TestOData.Data;
using TestOData.Models;

namespace TestOData.Controllers
{
    public class GradesController : ODataController
    {
        private readonly SchoolContext _context;

        public GradesController(SchoolContext context)
        {
            _context = context;
        }

        [EnableQuery]
        public IQueryable<Grade> Get()
        {
            return _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Course);
        }

        [EnableQuery]
        public async Task<IActionResult> Get(int key)
        {
            var grade = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Course)
                .FirstOrDefaultAsync(g => g.Id == key);

            if (grade == null)
            {
                return NotFound();
            }

            return Ok(grade);
        }

        public async Task<IActionResult> Post([FromBody] Grade grade)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            return Created(grade);
        }

        public async Task<IActionResult> Put(int key, [FromBody] Grade grade)
        {
            if (key != grade.Id)
            {
                return BadRequest();
            }

            _context.Entry(grade).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GradeExists(key))
                {
                    return NotFound();
                }
                throw;
            }

            return Updated(grade);
        }

        public async Task<IActionResult> Delete(int key)
        {
            var grade = await _context.Grades.FindAsync(key);
            if (grade == null)
            {
                return NotFound();
            }

            _context.Grades.Remove(grade);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool GradeExists(int id)
        {
            return _context.Grades.Any(g => g.Id == id);
        }
    }
}
