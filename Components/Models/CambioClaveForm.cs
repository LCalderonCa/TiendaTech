using System.ComponentModel.DataAnnotations;

namespace TiendaTech.Components.Models;

public class CambioClaveForm
{
    [Required(ErrorMessage = "Ingresa tu contraseña actual")]
    public string Actual { get; set; } = "";

    [Required(ErrorMessage = "Ingresa la nueva contraseña"), MinLength(4, ErrorMessage = "Mínimo 4 caracteres"), MaxLength(100)]
    public string Nueva { get; set; } = "";

    [Compare(nameof(Nueva), ErrorMessage = "Las contraseñas no coinciden")]
    public string Confirmacion { get; set; } = "";
}
