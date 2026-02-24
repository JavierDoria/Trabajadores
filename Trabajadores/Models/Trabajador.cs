using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Trabajadores.Validations;

namespace Trabajadores.Models
{
    public class Trabajador
    {
        [Key]
        public int IdTrabajador { get; set; }

        [Required]
        public string Nombres { get; set; }

        [Required]
        public string Apellidos { get; set; }

        [Required]
        public string TipoDocumento { get; set; }

        [Required]
        [DocumentoValido]
        public string NumeroDocumento { get; set; }

        [Required]
        [StringLength(1)]
        public string Sexo { get; set; }

        [Required]
        public DateTime FechaNacimiento { get; set; }

        public string? Foto { get; set; }

        [Required]
        public string Direccion { get; set; }

        [NotMapped]
        [ValidateNever]
        public IFormFile? FotoArchivo { get; set; }
    }
}
