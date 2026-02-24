using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Trabajadores.Validations
{
    public class DocumentoValidoAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string numero = value?.ToString() ?? "";

            var tipoProp = validationContext.ObjectType.GetProperty("TipoDocumento");
            string tipo = tipoProp?.GetValue(validationContext.ObjectInstance)?.ToString();

            if (string.IsNullOrEmpty(tipo))
                return new ValidationResult("Debe seleccionar el tipo de documento");

            if (tipo == "DNI")
            {
                if (!Regex.IsMatch(numero, @"^\d{8}$"))
                    return new ValidationResult("El DNI debe tener exactamente 8 dígitos numéricos");
            }

            if (tipo == "Pasaporte")
            {
                if (!Regex.IsMatch(numero, @"^[A-Za-z0-9]{6,9}$"))
                    return new ValidationResult("El Pasaporte debe tener entre 6 y 9 caracteres alfanuméricos");
            }

            return ValidationResult.Success;
        }
    }
}
