namespace Remindue.Core.Models;

public class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }

    // public string UpdateEmail(string email)
    // {
    //     if (!RegexUtilities.IsValidEmail(email))
    //         throw new ArgumentException("Invalid email address", nameof(email));

    //     return email;
    // }
}

