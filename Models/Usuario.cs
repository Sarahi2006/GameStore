using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Appweb2.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(200)]
        public string nombre { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string correo { get; set; }

        [Required]
        [StringLength(255)]

        public byte[] Password { get; set; }
        
        [Required]
        public string salt { get; set; }

        [Required]  
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public ICollection<Compra> Compras { get; set; }
    }
}
