namespace TiendaTech.Components.Models;

public record UbigeoItem(long Id, string Codigo, string Departamento, string Provincia, string Distrito)
{
    public string Texto => $"{Distrito} - {Provincia} ({Departamento})";
}
