namespace AI_Service.Services.Ollama.Models
{
    public class OllamaRequest
    {
        public string Model { get; set; } = string.Empty;

        public List<OllamaMessage> Messages { get; set; } = [];

        public List<object>? Tools { get; set; }

        public bool Stream { get; set; } = false;

        public string? KeepAlive { get; set; }
    }
}
