using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace VetMvc.Models;

[ModelMetadataType(typeof(DuenoMetadata))]
public partial class Dueno { }

public class DuenoMetadata
{
    [Required]
    [StringLength(14)] // permite formato con puntos y guion
    [Display(Name = "RUT")]
    [RutFormatoChile] // <— usa el nuevo atributo de FORMATO
    public string Rut { get; set; } = null!;

    [Required, StringLength(80)]
    public string Nombres { get; set; } = null!;

    [Required, StringLength(80)]
    public string Apellidos { get; set; } = null!;

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    [Required]
    [StringLength(9, MinimumLength = 9)]
    [Display(Name = "Teléfono")]
    [RegularExpression("^9\\d{8}$", ErrorMessage = "Numero invalido")]
    public string Telefono { get; set; } = null!;
}
