using System.Diagnostics;

namespace TiendaTech.Components.Services;

/// <summary>Registra en consola cada llamada a la API (solo en Development).</summary>
public class LogApiHandler(ILogger<LogApiHandler> log) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
    {
        var reloj = Stopwatch.StartNew();
        var cuerpo = req.Content is null ? "" : await req.Content.ReadAsStringAsync(ct);
        if (req.RequestUri!.AbsolutePath.Contains("authenticate")) cuerpo = "{ ...credenciales ocultas... }";

        var resp = await base.SendAsync(req, ct);
        var respuesta = await resp.Content.ReadAsStringAsync(ct);

        log.LogInformation("API {Metodo} {Url} -> {Status} ({Ms} ms)\n  request : {Req}\n  response: {Resp}",
            req.Method, req.RequestUri, (int)resp.StatusCode, reloj.ElapsedMilliseconds,
            cuerpo, respuesta.Length > 1500 ? respuesta[..1500] + "..." : respuesta);
        return resp;
    }
}
