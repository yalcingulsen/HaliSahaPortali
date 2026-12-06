using HaliSahaPortali.Data;
using HaliSahaPortali.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HaliSahaPortali.Controllers
{
    [Route("api/sahalar")]
    [ApiController]
    public class SahalarApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SahalarApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/sahalar
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Saha>>> GetSahalar()
        {
            return await _context.Sahalar.ToListAsync();
        }

        // GET: api/sahalar/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Saha>> GetSaha(int id)
        {
            var saha = await _context.Sahalar.FindAsync(id);
            if (saha == null) return NotFound();
            return saha;
        }

        // POST: api/sahalar
        [HttpPost]
        public async Task<ActionResult<Saha>> PostSaha(Saha saha)
        {
            _context.Sahalar.Add(saha);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSaha), new { id = saha.Id }, saha);
        }

        // PUT: api/sahalar/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSaha(int id, Saha saha)
        {
            if (id != saha.Id) return BadRequest();
            if (!await _context.Sahalar.AnyAsync(s => s.Id == id)) return NotFound();

            _context.Entry(saha).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/sahalar/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSaha(int id)
        {
            var saha = await _context.Sahalar.FindAsync(id);
            if (saha == null) return NotFound();

            _context.Sahalar.Remove(saha);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}