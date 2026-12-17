using System.Security.Claims;

namespace AI_Service.Services.Assitant.Interfaces
{
    public interface IAssistantToolsService
    {
        Task<object> GetTasksByUserAsync(string userName, ClaimsPrincipal currentUser, CancellationToken cancellationToken = default);
    }
}
