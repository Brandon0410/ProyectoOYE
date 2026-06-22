using Microsoft.AspNetCore.Identity;

namespace ProyectoOYE.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Vinculamos al usuario con su Salón (Tenant)
        public int? SalonId { get; set; }
        public Salon? Salon { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;
    }
}
