using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace loginRegisterJWT.models
{
    public class AplicationUser : IdentityUser
    {
        [Required , MaxLength(50)]
        public string FirstName { get; set;  }

        [Required, MaxLength(50)]
        public string lastName { get; set; }
    }
}
