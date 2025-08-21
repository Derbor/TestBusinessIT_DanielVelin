using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaTecnicaDanielVelin.Domain.Models
{
    [Table("client")]
    public class Client
    {
        [Key]
        [EmailAddress]
        [Column(TypeName = "varchar(255)")]
        public string Email { get; init; }
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; }
    }
}
