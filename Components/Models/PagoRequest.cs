namespace TiendaTech.Components.Models;

public record PagoRequest(string Metodo, string? SubMetodo, long? DatoFacturacionId);
