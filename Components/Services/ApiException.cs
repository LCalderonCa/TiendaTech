namespace TiendaTech.Components.Services;

/// <summary>Error de la API con el mensaje listo para mostrar y el codigo HTTP.</summary>
public class ApiException(string mensaje, int status) : Exception(mensaje)
{
    public int Status { get; } = status;
}
