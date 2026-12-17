using System.Security.Claims;

namespace AI_Service.Services.Assitant.Interfaces
{
    public interface IAssistantService
    {
        Task<string> SendMessageAsync(string message, ClaimsPrincipal currentUser, CancellationToken cancellationToken = default);
    }
}
