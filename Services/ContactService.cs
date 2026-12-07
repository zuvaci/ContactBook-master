using System.Diagnostics;
using ContactBook.Interfaces.Repositories;
using ContactBook.Interfaces.Services;
using ContactBook.Models;

namespace ContactBook.Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _contactRepository;
        public ContactService( IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }
        
        public Contact Add(Contact contact)
        {
            var entity = new Entities.Contact();
            entity.FirstName = contact.FirstName;
            entity.LastName = contact.LastName;
            entity.Email = contact.Email;
            entity.FullName = contact.FirstName + " " + contact.LastName;

            _contactRepository.Add(entity);
            _contactRepository.SaveChanges();

            return contact;

        }

        public bool AddTag(int contactId, int tagId)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            var entity = _contactRepository.GetById(id);
            if (entity != null)
            {
                _contactRepository.Delete(entity);
                return true;
            }
            return false;
        }

        public List <Contact> GetAll()
        {
            var entityList = _contactRepository.GetAll();
            var modelList = new List<Contact>();

            foreach (var entity in entityList) {
                var model = new Contact();
                model.Id = entity.Id;
                model.FirstName = entity.FirstName;
                model.LastName = entity.LastName;
                model.Email = entity.Email;

                modelList.Add(model);

            }
            return modelList;

        }

        public Contact GetById(int id)
        {
            var entity = _contactRepository.GetById(id);

            if (entity != null) {
                var model = new Contact();
                model.Id = entity.Id;
                model.FirstName = entity.FirstName;
                model.LastName = entity.LastName;
                model.Email = entity.Email;
                return model;
            }

            return new Contact();
            
        }

        public Contact Update(Contact contact)
        {
            var entity = _contactRepository.GetById(contact.Id);

            if (entity != null)
            {
                entity.FirstName = contact.FirstName;
                entity.LastName = contact.LastName;
                entity.Email = contact.Email;
                entity.FullName = contact.FirstName + " " + contact.LastName;
                

            }
            _contactRepository.SaveChanges();
            return contact;
        }
    }
}
