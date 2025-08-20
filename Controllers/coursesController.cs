    using jwt_practice.Data;
    using jwt_practice.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    namespace jwt_practice.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        [Authorize]

        public class coursesController : ControllerBase
        {
            private readonly AppDbContext _context;

            public coursesController(AppDbContext context)
            {
                _context = context;
            }

            // GET: api/courses
            [HttpGet]
            [Authorize(Roles  = "admin,user")]
            public async Task<ActionResult<IEnumerable<course>>> GetCourses()
            {
                return await _context.Courses.ToListAsync();
            }

            // GET: api/courses/5
            [HttpGet("{id}")]
            [Authorize(Roles = "admin,user")]   
            public async Task<ActionResult<course>> Getcourse(int id)
            {
                var course = await _context.Courses.FindAsync(id);

                if (course == null)
                {
                    return NotFound();
                }

                return course;
            }

            // PUT: api/courses/5
            // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
            [HttpPut("{id}")]
            [Authorize(Roles = "admin")]
            public async Task<IActionResult> Putcourse(int id, course course)
            {
                if (id != course.CourseId)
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
                    if (!courseExists(id))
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

            // POST: api/courses
            // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
            [HttpPost]
            [Authorize(Roles = "admin")]
            public async Task<ActionResult<course>> Postcourse(course course)
            {
                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                return CreatedAtAction("Getcourse", new { id = course.CourseId }, course);
            }

            // DELETE: api/courses/5
            [HttpDelete("{id}")]
            [Authorize(Roles = "admin")]
            public async Task<IActionResult> Deletecourse(int id)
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


            private bool courseExists(int id)
            {
                return _context.Courses.Any(e => e.CourseId == id);
            }
        }
    }
