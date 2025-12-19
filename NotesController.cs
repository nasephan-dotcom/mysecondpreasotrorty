using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.Models;

namespace NotesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotesController(AppDbContext context)
        {
            _context = context;
        }

        // POST /api/notes
        [HttpPost]
        public async Task<ActionResult<Note>> Create(Note note)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
        }

        // GET /api/notes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Note>>> GetAll()
        {
            return await _context.Notes.ToListAsync();
        }

        // GET /api/notes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Note>> GetById(int id)
        {
            var note = await _context.Notes.FindAsync(id);

            if (note == null)
                return NotFound();

            return note;
        }
    }
}
