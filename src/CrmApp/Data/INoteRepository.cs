namespace CrmApp.Data;

public interface INoteRepository
{
    List<Note> GetAll();
    void Add(Note n);
    void Delete(int id);
}
