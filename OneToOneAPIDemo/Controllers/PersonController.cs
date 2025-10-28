using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneToOneAPIDemo.Data;
using OneToOneAPIDemo.Models;

namespace OneToOneAPIDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PersonController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/person
        [HttpPost]
        public async Task<IActionResult> CreatePerson([FromBody] Person person)
        {
            if (person == null || person.Passport == null)
                return BadRequest("Person and Passport details are required.");

            _context.Persons.Add(person);
            await _context.SaveChangesAsync();

            return Ok(person);
        }

        // GET: api/person
        [HttpGet]
        public async Task<IActionResult> GetAllPersons()
        {
            var persons = await _context.Persons
                .Include(p => p.Passport)
                .ToListAsync();

            return Ok(persons);
        }

        // GET: api/person/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPersonById(int id)
        {
            var person = await _context.Persons
                .Include(p => p.Passport)
                .FirstOrDefaultAsync(p => p.PersonId == id);

            if (person == null)
                return NotFound();

            return Ok(person);
        }
    }
}
