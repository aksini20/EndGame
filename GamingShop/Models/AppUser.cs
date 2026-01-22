using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GamingShop.Models
{
    
    
        public class AppUser : IdentityUser
        {
            [Required]
            public string Name { get; set; }

            [Required]
            public string Surname { get; set; }
        }
    }

