using System.ComponentModel.DataAnnotations;

namespace TAREA_N2_ZAPATA.Models
{
    public class NuevaPeliculaViewModel
    {
        [Required(ErrorMessage = "El título es obligatorio.")]
        public required string Titulo { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        public required string Categoria { get; set; }

        [Required(ErrorMessage = "El año es obligatorio.")]
        [Range(1800, 2100, ErrorMessage = "El año debe ser válido.")]
        public int? Anio { get; set; }
    }
}