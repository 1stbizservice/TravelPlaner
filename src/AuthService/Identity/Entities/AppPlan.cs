using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Entities
{
    enum PlanLevel {Free, Pro, Ultra}
    internal class AppPlan
    {
        public Guid Id {get;set;}
        public string Name {get;set;} = string.Empty;
        public string Discription {get;set;} = string.Empty;

        public PlanLevel Level {get;set;} = PlanLevel.Free;
        
        public DateTime CreatedAt {get;set;} = DateTime.Now;
        [Required]
        public DateTime ModifiedAt {get;set;} = DateTime.Now;

     
    }
}