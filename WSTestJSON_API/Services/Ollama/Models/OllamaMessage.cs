namespace AI_Service.Services.Ollama.Models;

using System.Text.Json;

public class OllamaMessage
{
    public string Role { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public string? ToolName { get; set; }

    public List<OllamaToolCall>? ToolCalls { get; set; }
}

public class OllamaToolCall
{
    public OllamaFunctionCall Function { get; set; } = new();
}

public class OllamaFunctionCall
{
    public string Name { get; set; } = string.Empty;

    public JsonElement Arguments { get; set; }
}

