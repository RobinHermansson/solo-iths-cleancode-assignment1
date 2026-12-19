namespace CrmApp;

public class NoteRepository: INoteRepository
{
    public List<Note> GetAll() => Store.Notes;

    public void Add(Note n)
    {
        n.Id = Store.Notes.Select(note => note.Id).DefaultIfEmpty(0).Max() + 1;
        Store.Notes.Add(n);
    }

    public void Delete(int id)
    {
        Store.Notes.RemoveAll(n => n.Id == id);
    }

    public void DeleteAllForCustomer(int customerId)
    {
        Store.Notes.RemoveAll(n => n.CustomerId == customerId);
    }
}
