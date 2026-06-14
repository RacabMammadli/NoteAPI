using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NoteAPI.DTO;
using NoteAPI.Services;

namespace NoteAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly NoteService _noteService;

        public NotesController(NoteService noteService)
        {
            _noteService = noteService;
        }
        [HttpGet]
        public IActionResult GetAllNotes()
        {
            var notes = _noteService.GetAllNotes();
            return Ok(notes);
        }
        [HttpGet("{id}")]
        public IActionResult GetNoteById(int id)
        {
            var note = _noteService.GetNoteById(id);
            if (note == null)
            {
                return NotFound();
            }
            return Ok(note);
        }
        [HttpPost]
        public IActionResult Create(NoteDTO dto)
        {
            var createdNote = _noteService.Create(dto);
            return CreatedAtAction(nameof(GetNoteById), new { id = createdNote.Id }, createdNote);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteNoteById(int id)
        {
            var note = _noteService.DeleteNoteById(id);
            if (note == null)
            {
                return NotFound();
            }
            return Ok(note);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateNote(int id, NoteDTO dto)
        {
            var updatedNote = _noteService.UpdateNote(id, dto);
            if (updatedNote == null)
            {
                return NotFound();
            }
            return Ok(updatedNote);
        }
    }
}
