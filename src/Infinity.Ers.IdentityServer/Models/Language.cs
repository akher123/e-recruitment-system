using System.ComponentModel.DataAnnotations;

namespace Infinity.Ers.IdentityServer.Models
{
    public class Language
    {
        [Key]
        [MaxLength(5)]
        public string CultureCode { get; set; }

        [MaxLength(50)]
        public string DisplayName { get; set; }
    }
}