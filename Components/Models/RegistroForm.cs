using System.ComponentModel.DataAnnotations;

namespace TiendaTech.Components.Models;

public class RegistroForm
{
    [Required(ErrorMessage = "Ingresa tus nombres"), StringLength(100)]
    public string Nombres { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tus apellidos"), StringLength(100)]
    public string Apellidos { get; set; } = "";

    [Required] public string TipoDocumento { get; set; } = "DNI";

    [Required(ErrorMessage = "Ingresa tu número de documento"), StringLength(15)]
    public string NumeroDocumento { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tu celular"), RegularExpression(@"^9\d{8}$", ErrorMessage = "9 dígitos, empieza con 9")]
    public string Celular { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tu correo"), EmailAddress(ErrorMessage = "Correo no válido"), StringLength(50)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Ingresa una contraseña"), MinLength(6, ErrorMessage = "Mínimo 6 caracteres")]
    public string Password { get; set; } = "";

    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden")]
    public string Confirmacion { get; set; } = "";

    public bool AceptaPublicidad { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Debes aceptar los términos")]
    public bool AceptaTerminos { get; set; }
}
