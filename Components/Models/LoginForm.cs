using System.ComponentModel.DataAnnotations;

namespace TiendaTech.Components.Models;

public class LoginForm
{
    // JHipster acepta el login o el correo del usuario
    [Required(ErrorMessage = "Ingresa tu correo o usuario")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tu contraseña")]
    public string Password { get; set; } = "";

    public bool RememberMe { get; set; } = true;
}
