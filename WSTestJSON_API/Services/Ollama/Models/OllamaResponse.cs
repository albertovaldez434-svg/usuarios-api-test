namespace AI_Service.Services.Ollama.Models
{
    public class OllamaResponse
    {
        public string Model { get; set; } = string.Empty;

        public OllamaMessage Message { get; set; } = new();

        public bool Done { get; set; }
    }
}
