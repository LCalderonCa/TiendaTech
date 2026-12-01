namespace TiendaTech.Components.Models;

public record ComprobanteItem(string Tipo, string Serie, int Numero, string EstadoSunat, decimal Total, DateTimeOffset Fecha, string Receptor);
