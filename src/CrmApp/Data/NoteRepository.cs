namespace CrmApp.Data;

public class NoteRepository : INoteRepository
{
    private readonly List<Note> _notes;
    private int _nextId;

    public NoteRepository() : this(SeedData.Notes()) { }

    public NoteRepository(List<Note> notes)
    {
        _notes = notes;
        _nextId = notes.Count == 0 ? 1 : notes.Max(n => n.Id) + 1;
    }

    public List<Note> GetAll() => _notes;
    public void Add(Note n)
    {
        n.Id = _nextId++;
        _notes.Add(n);
    }
    public void Delete(int id) => _notes.RemoveAll(n => n.Id == id);
}
