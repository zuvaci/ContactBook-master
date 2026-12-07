using ContactBook.Models;

namespace ContactBook.Interfaces.Services
{
    public interface IContactService
    {
        List<Contact> GetAll();
        Contact GetById(int id);
        Contact Add(Contact contact);
        Contact Update(Contact contact);
        bool Delete(int id);
        bool AddTag(int contactId, int tagId);
    }
}
