using ContactAPI.Model;

namespace ContactAPI.Persistence.Interface;

public interface IContactRepository
{
    Contact Add(Contact contact);

    Contact? GetById(Guid id);

    IEnumerable<Contact> GetAll();

    Contact? Update(Guid id, Contact contact);

    Contact? DeleteById(Guid id);

    void Clear();
}