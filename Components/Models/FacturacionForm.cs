using System.ComponentModel.DataAnnotations;

namespace TiendaTech.Components.Models;

public class FacturacionForm
{
    [Required(ErrorMessage = "Ingresa el RUC"), RegularExpression(@"^(10|20)\d{9}$", ErrorMessage = "11 dígitos, empieza con 10 o 20")]
    public string Ruc { get; set; } = "";

    [Required(ErrorMessage = "Ingresa la razón social"), StringLength(200)]
    public string RazonSocial { get; set; } = "";

    [Required(ErrorMessage = "Ingresa la dirección fiscal"), StringLength(250)]
    public string DireccionFiscal { get; set; } = "";

    public bool Predeterminado { get; set; }
}
