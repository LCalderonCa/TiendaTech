namespace TiendaTech.Components.Models;

public record PagoItem(string Metodo, string? SubMetodo, string Estado, decimal Monto, DateTimeOffset Fecha, string? NroTransaccion);
