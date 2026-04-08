using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Entities
{
    class AppRole : IdentityRole<Guid>
    {
        public string Description {get;set;} = string.Empty;
        public DateTime CreatedAt {get;set;} = DateTime.Now;
        [Required]
        public DateTime ModifiedAt {get;set;} = DateTime.Now;
    }

}