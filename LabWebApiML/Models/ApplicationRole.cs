using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Lab05WebApiML.Models
{
    public class ApplicationRole : IdentityRole
    {
        [StringLength(500)]
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        //nivel de prioridad del rol (para jerarquia)
        public int Priority { get; set; }

        public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();


        public void Prueba()
        {
            var appUser = new ApplicationUser();
        }

    }
}
