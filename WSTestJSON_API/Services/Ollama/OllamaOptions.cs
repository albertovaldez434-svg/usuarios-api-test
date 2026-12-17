namespace AI_Service.Services.Ollama
{
    public class OllamaOptions
    {
        public string BaseUrl { get; set; } = "http://localhost:11434";
        public string Model { get; set; } = "qwen3:8b";
        public string KeepAlive { get; set; } = "5m";
        public int MaxToolIterations { get; set; } = 3;
    }
}
