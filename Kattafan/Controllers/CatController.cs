using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CatImageApi.Data;
using CatImageApi.Models;

namespace CatImageApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatController : ControllerBase
    {
        private readonly CatDbContext _context;
        private static readonly Random _random = new();

        public CatController(CatDbContext context)
        {
            _context = context;
        }

        [HttpGet("random")]
        public async Task<ActionResult<Cat>> GetRandomCat()
        {
            var count = await _context.Cats.CountAsync();
            if (count == 0)
                return NotFound("Tomt! Lägg till några katter först");

            var randomIndex = _random.Next(0, count);
            var cat = await _context.Cats.Skip(randomIndex).FirstOrDefaultAsync();

            return Ok(cat);
        }

        [HttpGet("random/{count:int}")]
        public async Task<ActionResult<IEnumerable<Cat>>> GetRandomCats(int count)
        {
            if (count <= 0) return BadRequest("Ge mig ett positivt tal...");

            var totalCats = await _context.Cats.CountAsync();
            if (totalCats == 0)
                return NotFound("Tomt! Lägg till några katter först");

            count = Math.Min(count, totalCats);

            var allCats = await _context.Cats.ToListAsync();
            var randomCats = allCats.OrderBy(x => _random.Next()).Take(count).ToList();

            return Ok(randomCats);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cat>>> GetAllCats()
        {
            return Ok(await _context.Cats.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cat>> GetCat(int id)
        {
            var cat = await _context.Cats.FindAsync(id);
            if (cat == null) return NotFound($"Ingen katt med id {id}");
            return Ok(cat);
        }

        // hämta katter efter ras
        [HttpGet("breed/{breed}")]
        public async Task<ActionResult<IEnumerable<Cat>>> GetCatsByBreed(string breed)
        {
            var cats = await _context.Cats
                .Where(c => c.Breed.ToLower() == breed.ToLower())
                .ToListAsync();

            if (!cats.Any()) return NotFound($"Hittade ingen {breed}");

            return Ok(cats);
        }

        // söker katter på namn (case insensitive)
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Cat>>> SearchCats([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return BadRequest("Skriv nåt att söka på");

            var result = await _context.Cats
                .Where(c => c.Name.ToLower().Contains(q.ToLower()))
                .ToListAsync();

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Cat>> CreateCat(Cat cat)
        {
            _context.Cats.Add(cat);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCat), new { id = cat.Id }, cat);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCat(int id, Cat cat)
        {
            if (id != cat.Id) return BadRequest("Id stämmer inte");

            _context.Entry(cat).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Cats.AnyAsync(e => e.Id == id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCat(int id)
        {
            var cat = await _context.Cats.FindAsync(id);
            if (cat == null)
                return NotFound();

            _context.Cats.Remove(cat);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}