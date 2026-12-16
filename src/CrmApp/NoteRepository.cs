namespace CrmApp
{
    public class NoteRepository: INoteRepository
    {
        public List<Note> GetAll() => Store.Notes;

        public void Add(Note n)
        {
            n.Id = Store.Notes.Count + 1;
            Store.Notes.Add(n);
        }

        public void Delete(int id)
        {
            Store.Notes.RemoveAll(n => n.Id == id);
        }
    }
}
