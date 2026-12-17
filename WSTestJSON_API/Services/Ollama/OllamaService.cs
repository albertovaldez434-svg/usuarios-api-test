namespace AI_Service.Services.Ollama;

using AI_Service.Services.Ollama.Models;
using AI_Service.Services.Ollama.Services;
using System.Net.Http.Json;

public class OllamaService : IOllamaService
{
    private readonly HttpClient _http;
    private readonly ILogger<OllamaService> _logger;

    public OllamaService (HttpClient http, ILogger<OllamaService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<OllamaResponse> ChatAsync(OllamaRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/chat", request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(
                    cancellationToken
                );

                _logger.LogError(
                    "Error de Ollama: {StatusCode} - {Error}",
                    response.StatusCode,
                    error
                );

                throw new HttpRequestException(
                    $"Ollama respondió con error: {response.StatusCode}"
                );
            }

            var result = await response.Content.ReadFromJsonAsync<OllamaResponse>(
                cancellationToken: cancellationToken
            );

            return result ?? throw new InvalidOperationException(
                "Ollama devolvió una respuesta vacía."
            );
        }
        catch(HttpRequestException ex)
        {
            _logger.LogError(ex, "Error de comunicación con Ollama.");
            throw;
        }
        catch (TaskCanceledException ex)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Tiempo de espera agotado al consultar Ollama.");
            throw;
        }
    }
}
