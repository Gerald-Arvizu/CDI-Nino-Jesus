using System.Text.Json;

namespace WEB_CDI_NINO_JESUS.Services;

internal static class ApiResponseHelper
{
    public static async Task<string> ErrorMessageAsync(
        HttpResponseMessage response,
        string fallback)
    {
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            return "La API no pudo autenticar la solicitud. Cierra sesión e inicia sesión nuevamente.";
        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            return "No tienes permiso para realizar esta operación.";

        try
        {
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = json.RootElement;
            foreach (var property in new[] { "mensaje", "detail", "title" })
            {
                if (root.TryGetProperty(property, out var message) &&
                    message.ValueKind == JsonValueKind.String &&
                    !string.IsNullOrWhiteSpace(message.GetString()))
                {
                    return message.GetString()!;
                }
            }

            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var validationMessages = errors.EnumerateObject()
                    .SelectMany(field => field.Value.ValueKind == JsonValueKind.Array
                        ? field.Value.EnumerateArray()
                            .Where(value => value.ValueKind == JsonValueKind.String)
                            .Select(value => value.GetString())
                        : Enumerable.Empty<string?>())
                    .Where(value => !string.IsNullOrWhiteSpace(value))
                    .Distinct(StringComparer.Ordinal)
                    .ToArray();

                if (validationMessages.Length > 0)
                    return string.Join(" ", validationMessages);
            }
        }
        catch (JsonException)
        {
            // Si la API no envió JSON legible, se usa el mensaje general.
        }

        return fallback;
    }
}
