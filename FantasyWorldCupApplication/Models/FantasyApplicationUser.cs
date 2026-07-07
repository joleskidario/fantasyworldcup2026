using Microsoft.AspNetCore.Identity;

namespace FantasyWorldCupApplication.Models;

public class FantasyApplicationUser : IdentityUser
{
    
    public string FirstName { get; set; }
    
    public string LastName { get; set; }
    
    
}