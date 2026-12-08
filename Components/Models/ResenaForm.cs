using System.ComponentModel.DataAnnotations;

namespace TiendaTech.Components.Models;

public class ResenaForm
{
    [Range(1, 5, ErrorMessage = "Elige de 1 a 5 estrellas")]
    public int Calificacion { get; set; } = 5;

    [StringLength(1000)]
    public string? Comentario { get; set; }
}
