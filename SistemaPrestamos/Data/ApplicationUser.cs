using Microsoft.AspNetCore.Identity;

namespace SistemaPrestamos.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;
    }
}
