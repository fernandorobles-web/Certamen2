using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace VetMvc.Models
{
    /// Valida formato de RUT chileno:
    /// - 7 u 8 dígitos antes del guion (con o sin puntos)
    /// - Guion obligatorio
    /// - DV: 0-9 o K/k
    public class RutFormatoChileAttribute : ValidationAttribute
    {
        // Acepta: 12345678-9  |  12.345.678-9
        private static readonly Regex Rx = new(@"^(\d{7,8}|\d{1,2}(?:\.\d{3}){2})-[0-9Kk]$",
                                               RegexOptions.Compiled);

        public override bool IsValid(object? value)
        {
            var s = value?.ToString()?.Trim();
            if (string.IsNullOrEmpty(s)) return true; // [Required] se encarga del vacío
            return Rx.IsMatch(s);
        }

        public override string FormatErrorMessage(string name) =>
            $" Rut Invalido";
    }
}
