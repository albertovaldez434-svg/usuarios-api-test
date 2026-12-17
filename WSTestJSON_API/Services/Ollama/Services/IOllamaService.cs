using AI_Service.Services.Ollama.Models;

namespace AI_Service.Services.Ollama.Services
{
    public interface IOllamaService
    {
        Task<OllamaResponse> ChatAsync(
        OllamaRequest request,
        CancellationToken cancellationToken = default);
    }
}
