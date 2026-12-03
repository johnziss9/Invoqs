using System.Text.Json;

namespace Invoqs.Models
{
    /// <summary>
    /// The API returns refusals as {"error":"..."} with the message already in Greek. This
    /// pulls that message out so pages can show it directly instead of raw JSON.
    /// </summary>
    public static class ApiError
    {
        public static string Extract(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return "Η ενέργεια απέτυχε.";

            try
            {
                using var document = JsonDocument.Parse(responseBody);

                if (document.RootElement.TryGetProperty("error", out var error))
                    return error.GetString() ?? responseBody;

                if (document.RootElement.TryGetProperty("errors", out var errors) &&
                    errors.ValueKind == JsonValueKind.Array)
                {
                    var messages = errors.EnumerateArray()
                        .Select(e => e.TryGetProperty("message", out var m) ? m.GetString() : null)
                        .Where(m => !string.IsNullOrWhiteSpace(m))
                        .ToList();

                    if (messages.Count > 0)
                        return string.Join(" ", messages);
                }

                return responseBody;
            }
            catch (JsonException)
            {
                // Not JSON; the body is already a plain message.
                return responseBody;
            }
        }
    }
}
