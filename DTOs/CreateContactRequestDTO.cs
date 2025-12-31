namespace ContactAPI.DTOs;

public record CreateContactRequestDTO
(
    string FirstName,
    string LastName,
    string PhoneNumber,
    string Email
);