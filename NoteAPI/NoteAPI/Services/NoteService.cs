using NoteAPI.DTO;
using NoteAPI.Model;

namespace NoteAPI.Services
{
    public class NoteService
    {
        public List<Note> Notes=new();
        int nextId = 1;
        public List<Note> GetAllNotes()
        {
            return Notes;
        }
        public Note Create(NoteDTO noteDTO)
        {
            var note = new Note
            {
                Id = nextId++,
                Title = noteDTO.Title,
                Content = noteDTO.Content,
                Date = DateTime.Now
            };
            Notes.Add(note);
            return note;
        }
        public Note GetNoteById(int id)
        {
            Note wantedNote = Notes.FirstOrDefault(n => n.Id == id);
            return wantedNote;
        }
        public Note DeleteNoteById(int id)
        {
            var note = Notes.FirstOrDefault(n => n.Id == id);
            if (note != null)
            {
                Notes.Remove(note);
                return note;
            }
            else
            {
                return null;
            }
        }
        public Note UpdateNote(int id, NoteDTO UpdatedNote)
        {
            var wantedNote = Notes.FirstOrDefault(n=> n.Id == id);
            if (wantedNote != null)
            {
                wantedNote.Title=UpdatedNote.Title;
                wantedNote.Content=UpdatedNote.Content;
                return wantedNote;
            }
            else
            {
                return null;
            }
        }
    }
}

