using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Domain.Entities
{
    internal class AppUserGroup
    {
        public Guid Id {get;set;}
        public string Name {get;set;} = string.Empty;
        public string Discription {get;set;} = string.Empty;

        public AppUser? Admin {get;set;}

        public int MemberLimit {get;set;} = 0;
        
        public DateTime CreatedAt {get;set;} = DateTime.Now;
        [Required]
        public DateTime ModifiedAt {get;set;} = DateTime.Now;
    }
}