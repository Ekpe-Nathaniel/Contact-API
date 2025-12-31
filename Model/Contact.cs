using ContactAPI.Model.Common;

namespace ContactAPI.Model;

public class Contact:Entity
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }
    
    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }
}