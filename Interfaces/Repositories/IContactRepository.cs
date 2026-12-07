using ContactBook.Entities;

namespace ContactBook.Interfaces.Repositories
{
    public interface IContactRepository
    {
        List<Contact> GetAll();
        Contact? GetById(int id);
        Contact? GetDetail(int id);

        void Add(Contact contact);
        void Update(Contact contact);
        void Delete(Contact contact);
        void SaveChanges();
    }
}
