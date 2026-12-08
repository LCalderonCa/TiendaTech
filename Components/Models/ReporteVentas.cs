namespace TiendaTech.Components.Models;

public record ReporteVentas(List<VentaTienda> PorTienda, List<ConteoEstado> PorEstado, decimal TotalVentas);
