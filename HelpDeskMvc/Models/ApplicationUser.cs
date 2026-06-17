using Microsoft.AspNetCore.Identity;

namespace HelpDeskMvc.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
