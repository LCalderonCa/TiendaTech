namespace TiendaTech.Components.Models;

public record Pagina<T>(List<T> Items, long Total, int Page, int Size)
{
    public int TotalPaginas => Size == 0 ? 0 : (int)Math.Ceiling(Total / (double)Size);
}
