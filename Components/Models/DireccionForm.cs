using System.ComponentModel.DataAnnotations;

namespace TiendaTech.Components.Models;

public class DireccionForm
{
    [Required(ErrorMessage = "Ponle un nombre (Casa, Oficina...)"), StringLength(30)]
    public string Alias { get; set; } = "Casa";

    [Required(ErrorMessage = "Ingresa la dirección"), StringLength(200)]
    public string Direccion { get; set; } = "";

    [StringLength(200)] public string? Referencia { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "Elige el distrito")]
    public long UbigeoId { get; set; }

    public bool Predeterminada { get; set; }
}
