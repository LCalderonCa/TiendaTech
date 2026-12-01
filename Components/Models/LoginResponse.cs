namespace TiendaTech.Components.Models;

public record LoginResponse([property: System.Text.Json.Serialization.JsonPropertyName("id_token")] string IdToken);
