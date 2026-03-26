using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Appweb2.Models
{
    public class VideoJuegos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string titulo { get; set; }

        [Required]
        public decimal precio { get; set; }

        [Required]
        public string categoria { get; set; }

        [Required]
        public string descripcion { get; set; }

        public string? ImagenUrl { get; set; }

        // ─── CAMPOS NUEVOS ───────────────────────────────────────────────

        /// <summary>Edad mínima recomendada (reemplaza el +12 quemado)</summary>
        [Required]
        [Display(Name = "Edad mínima")]
        public int EdadMinima { get; set; } = 0;

        /// <summary>true = aparece en la sección "Nuevos Juegos"</summary>
        [Display(Name = "Juego nuevo")]
        public bool EsNuevo { get; set; } = false;

        /// <summary>true = aparece en la sección "Promociones"</summary>
        [Display(Name = "En promoción")]
        public bool EsPromocion { get; set; } = false;

        /// <summary>Fecha en que se agregó al catálogo (para ordenar "últimos 12")</summary>
        [Display(Name = "Fecha agregado")]
        public DateTime FechaAgregado { get; set; } = DateTime.Now;
    }
}
