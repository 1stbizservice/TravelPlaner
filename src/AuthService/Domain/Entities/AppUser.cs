using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Entities
{
    internal class AppUser : IdentityUser<Guid>
    {
        public string DisplayName {get;set;} = string.Empty;
        public string? AvatarUrl {get;set;}

        public ICollection<AppUserGroup>? Groups {get;set;}

        [Required]
        public required AppPlan Plans {get;set;}
        [Required]
        public DateTime CreatedAt {get;set;} = DateTime.Now;
        [Required]
        public DateTime ModifiedAt {get;set;} = DateTime.Now;
    }

}