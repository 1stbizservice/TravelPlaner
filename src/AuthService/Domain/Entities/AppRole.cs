using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Duende.IdentityModel;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Domain.Entities
{
    class AppRole : IdentityRole<Guid>
    {
        public string Description {get;set;} = string.Empty;
        public DateTime CreatedAt {get;set;} = DateTime.Now;
        [Required]
        public DateTime ModifiedAt {get;set;} = DateTime.Now;
    }
}