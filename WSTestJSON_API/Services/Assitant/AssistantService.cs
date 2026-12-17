using AI_Service.Services.Assitant.Interfaces;
using AI_Service.Services.Ollama;
using AI_Service.Services.Ollama.Models;
using AI_Service.Services.Ollama.Services;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Json;

namespace AI_Service.Services.Assitant
{
    public class AssistantService : IAssistantService
    {
        private readonly IOllamaService _ollamaService;
        private readonly IAssistantToolsService _toolsService;
        private readonly OllamaOptions _options;

        public AssistantService(IOllamaService ollamaService, IAssistantToolsService toolsService, IOptions<OllamaOptions> options)
        {
            _ollamaService = ollamaService;
            _toolsService = toolsService;
            _options = options.Value;
        }

        public async Task<string> SendMessageAsync(string message, ClaimsPrincipal currentUser, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return "Escribe una pregunta para poder ayudarte";
            }

            var messages = new List<OllamaMessage>
            {
                new(){
                    Role = "system",
                    Content = """
                        Eres un asistente de gestión de tareas Kanban.
                        Responde siempre en español.

                        Utiliza las herramientas disponibles cuando necesites
                        consultar información de usuarios o tareas.

                        Nunca inventes usuarios, tareas ni resultados.
                        Nunca afirmes haber consultado información si no
                        ejecutaste la herramienta correspondiente.

                        No intentes modificar, crear ni eliminar información.
                        Respeta siempre los resultados y errores devueltos
                        por las herramientas.
                        """
                },
                new()
                {
                    Role = "user",
                    Content = message
                }
            };

            var tools = GetAvailableTools();

            for (int i = 0; i < _options.MaxToolIterations; i++)
            {
                var request = new OllamaRequest
                {
                    Model = _options.Model,
                    Messages = messages,
                    Tools = tools,
                    Stream = false,
                    KeepAlive = _options.KeepAlive
                };

                var response = await _ollamaService.ChatAsync(
                    request,
                    cancellationToken
                );

                var assistantMessage = response.Message;

                if (assistantMessage.ToolCalls == null ||
                    assistantMessage.ToolCalls.Count == 0)
                {
                    return assistantMessage.Content;
                }

                // Conservar la respuesta original de Ollama.
                messages.Add(assistantMessage);

                foreach (var toolCall in assistantMessage.ToolCalls)
                {
                    var function = toolCall.Function;

                    object result;

                    switch (function.Name)
                    {
                        case "get_tasks_by_user":

                            var userName = function.Arguments
                                .GetProperty("userName")
                                .GetString();

                            if (string.IsNullOrWhiteSpace(userName))
                            {
                                result = new { error = "Nombre de usuario inválido." };
                                break;
                            }

                            result = await _toolsService.GetTasksByUserAsync(
                                userName,
                                currentUser,
                                cancellationToken
                            );

                            break;

                        default:
                            result = new { error = "Herramienta no disponible." };
                            break;
                    }

                    messages.Add(new OllamaMessage
                    {
                        Role = "tool",
                        ToolName = function.Name,
                        Content = JsonSerializer.Serialize(result)
                    });
                }
            }

            // Después de alcanzar el límite de herramientas,
            // solicitar una respuesta sin permitir más llamadas.
            var finalResponse = await _ollamaService.ChatAsync(
                new OllamaRequest
                {
                    Model = _options.Model,
                    Messages = messages,
                    Stream = false,
                    KeepAlive = _options.KeepAlive
                },
                cancellationToken
            );

            return finalResponse.Message.Content;
        }

        private static List<object> GetAvailableTools()
        {
            return
            [
                new
            {
                type = "function",
                function = new
                {
                    name = "get_tasks_by_user",
                    description = "Consulta las tareas Kanban asignadas a un usuario.",
                    parameters = new
                    {
                        type = "object",
                        properties = new
                        {
                            userName = new
                            {
                                type = "string",
                                description = "Nombre del usuario que se desea consultar."
                            }
                        },
                        required = new[] { "userName" }
                    }
                }
            }
            ];
        }
    }
}
