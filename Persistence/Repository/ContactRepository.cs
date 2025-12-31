using ContactAPI.Model;
using ContactAPI.Persistence.Interface;

namespace ContactAPI.Persistence.Repository;

public class ContactRepository : IContactRepository
{
    private static readonly List<Contact> _contactList = new List<Contact>();

    public Contact Add(Contact contact)
    {
        _contactList.Add(contact);
        return contact;
        
    }

    public Contact? DeleteById(Guid id)
    {
        var contact = _contactList.FirstOrDefault(b => b.Id == id);
        if (contact == null)
        {
            return null;
        }
        
        contact.DeletedAt = DateTime.UtcNow.ToString();
        return contact;
    }

    public IEnumerable<Contact> GetAll()
    {
        return _contactList.Where(b => b.DeletedAt == null);
    }

    public Contact? GetById(Guid id)
    {
        var contact = _contactList.FirstOrDefault(b => b.Id == id && b.DeletedAt == null);
        if (contact == null)
        {
            return null;
        }

        return contact;
       
    }

    public Contact? Update(Guid id, Contact contact)
    {
        var targetContact = _contactList.FirstOrDefault(b => b.Id == id && b.DeletedAt == null);
        if (targetContact == null)
        {
            return null;
        }

        return contact;

    }
    
     public void Clear()
    {
        _contactList.Clear();
    }
}