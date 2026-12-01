namespace TiendaTech.Components.Models;

public record CarritoDto(List<CarritoLinea> Items, int CantidadSeleccionada, decimal SubtotalSeleccionado)
{
    public int CantidadActiva => Items.Where(i => i.Estado == "ACTIVO").Sum(i => i.Cantidad);
}
