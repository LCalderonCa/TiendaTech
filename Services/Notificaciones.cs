namespace TiendaTech.Services;

public sealed record Notificacion(Guid Id, string Mensaje, string Tipo, string? Enlace, string? TextoEnlace);

/// <summary>Notificaciones emergentes (toasts) del circuito del usuario. Se cierran solas a los pocos segundos.</summary>
public sealed class Notificaciones
{
    private const int Maximo = 4;
    private static readonly TimeSpan Duracion = TimeSpan.FromSeconds(4.5);
    private readonly List<Notificacion> items = [];
    private readonly Lock candado = new();

    public event Action? Cambio;

    public IReadOnlyList<Notificacion> Items { get { lock (candado) return [.. items]; } }

    public void Exito(string mensaje, string? enlace = null, string? textoEnlace = null) => Mostrar(mensaje, "success", enlace, textoEnlace);
    public void Info(string mensaje) => Mostrar(mensaje, "info");
    public void Error(string mensaje) => Mostrar(mensaje, "danger");

    public void Quitar(Guid id)
    {
        bool quitado;
        lock (candado) quitado = items.RemoveAll(n => n.Id == id) > 0;
        if (quitado) Cambio?.Invoke();
    }

    private void Mostrar(string mensaje, string tipo, string? enlace = null, string? textoEnlace = null)
    {
        var n = new Notificacion(Guid.NewGuid(), mensaje, tipo, enlace, textoEnlace);
        lock (candado)
        {
            items.Add(n);
            if (items.Count > Maximo) items.RemoveAt(0);
        }
        Cambio?.Invoke();
        _ = Task.Delay(Duracion).ContinueWith(_ => Quitar(n.Id), TaskScheduler.Default);
    }
}
