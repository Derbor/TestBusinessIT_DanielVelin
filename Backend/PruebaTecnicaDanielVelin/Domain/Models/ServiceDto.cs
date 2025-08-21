using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PruebaTecnicaDanielVelin.Domain.Models
{
    public class ServiceDto
    {
        [Required]
        public string name { get; set; }
        [Required]
        public string description { get; set; }
    }
}
