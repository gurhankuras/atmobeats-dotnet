namespace mobil.Entities;

public class User
{
    public long Id { get; set; }
    
    public string Username { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
    
    public string? FirstName { get; set; }
    
    public string? LastName { get; set; }
    
    public string? Email { get; set; }
    
    public string? CountryCode { get; set; }
    
    public string? PhoneNumber { get; set; }
    
    public string? PhoneE164 => 
        !string.IsNullOrWhiteSpace(CountryCode) && !string.IsNullOrWhiteSpace(PhoneNumber)
            ? CountryCode + PhoneNumber
            : null;
}

