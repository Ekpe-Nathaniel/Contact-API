using ContactAPI.DTOs;
using ContactAPI.Model;
using ContactAPI.Persistence.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ContactAPI.Controller;

[ApiController]
[Route("api/[controller]")]

public class ContactController : ControllerBase
{
    private readonly IContactRepository _contactRepository;

    public ContactController(IContactRepository contactRepository)
    {
        _contactRepository = contactRepository;
    }

    [HttpPost]

    public IActionResult CreateContact(CreateContactRequestDTO request)
    {
        var contact = new Contact
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email
        };

        _contactRepository.Add(contact);
        return Ok(contact);
    }

    [HttpGet]
    public IActionResult GetAllContacts()
    {
        return Ok(_contactRepository.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetContactById(Guid id)
    {
        var contact = _contactRepository.GetById(id);
        if (contact == null)
        {
            return NotFound();
        }
        return Ok(contact);
    }

    [HttpDelete]
    public IActionResult DeleteAllContact()
    {
        _contactRepository.Clear();
        return NoContent();
    }

[HttpDelete("{id}")]
public IActionResult DeleteContactById(Guid id)
{
    var contact = _contactRepository.DeleteById(id);
    if (contact == null)
    {
        return NotFound();
    }

    //_contactRepository.Remove(id); 
    return NoContent();
}




    [HttpPut("{id}")]
    public IActionResult UpdateContactById (Guid id, [FromBody] Contact updateContact)
    {
        var existingContact = _contactRepository.GetById(id);
        if (existingContact == null)
        {
            return NotFound();
        }

        existingContact.FirstName = updateContact.FirstName;
        existingContact.PhoneNumber = updateContact.PhoneNumber;

        return Ok(existingContact);
    }
}