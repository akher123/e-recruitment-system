using Microsoft.AspNet.Identity.EntityFramework;
using System.ComponentModel.DataAnnotations;

namespace Infinity.Ers.IdentityServer.Models
{
    public class Role : IdentityRole
    {
        [MaxLength(36)]
        public string CompanyId { get; set; }
    }
}