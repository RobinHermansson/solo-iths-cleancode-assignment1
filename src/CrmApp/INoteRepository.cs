namespace CrmApp
{
    public interface INoteRepository
    {
        List<Note> GetAll();
        void Add(Note note);
        void Delete(int id);
        void DeleteAllForCustomer(int customerId);
    }
}
