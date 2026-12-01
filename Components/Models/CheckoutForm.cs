namespace TiendaTech.Components.Models;

public class CheckoutForm
{
    public string TipoEntrega { get; set; } = "DELIVERY";
    public long? DireccionId { get; set; }
    public long? TiendaId { get; set; }
    public string TipoComprobante { get; set; } = "BOLETA";
    public long? DatoFacturacionId { get; set; }
    public string? CuponCodigo { get; set; }
    public string? Observaciones { get; set; }
}
