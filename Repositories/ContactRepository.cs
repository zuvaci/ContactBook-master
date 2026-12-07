using ContactBook.Entities;
using ContactBook.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ContactBook.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _context;


        public ContactRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Contact contact)
        {
            _context.Add(contact);
            SaveChanges();
        }

        public void Delete(Contact contact)
        {
            _context.Contacts.Remove(contact);
            SaveChanges();
        }

        public List<Contact> GetAll()
        {
            var contactList = _context.Contacts.ToList();
            return contactList;
        }

        public Contact? GetById(int id)
        {
            var contact  = _context.Contacts.FirstOrDefault(e => e.Id == id);
            return contact;
        }

        public Contact? GetDetail(int id)
        {
            return _context.Contacts
                                   .Include(c => c.Notes)
                                   .Include(c => c.ContactTags)
                                   .ThenInclude(ct => ct.Tag)
                                   .FirstOrDefault(c => c.Id == id);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public void Update(Contact contact)
        {
            _context.Contacts.Update(contact);
            SaveChanges();
        }
    }
}
