using AI_Service.Services.Assitant.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WSTestJSON_API.Data;

namespace AI_Service.Services.Assitant
{
    public class AssistantToolsService
    {
        private readonly APIDbContext _context;
        private readonly ILogger<AssistantToolsService> _logger;

        public AssistantToolsService(APIDbContext context, ILogger<AssistantToolsService> logger)
        {
            _context = context;
            _logger = logger;
        };

        public async Task<object> GetTasksByUserAsync(string userName, ClaimsPrincipal currentUser, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return new { error = "Debes proporcionar un nombre de usuario." };
            }

            // Identificar al usuario autenticado mediante JWT.
            var userIdClaim = currentUser.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            var roleId = currentUser.FindFirst(
                ClaimTypes.Role)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                return new { error = "No se pudo identificar al usuario autenticado." };
            }

            var isAdmin = roleId == "1";

            try
            {
                var searchTerm = userName.Trim().ToLower();

                // Buscar usuarios por nombre o apellidos.
                var usersQuery = _context.Usuarios
                    .AsNoTracking()
                    .Where(u =>
                        u.Nombre.ToLower().Contains(searchTerm) ||
                        u.Apellidos.ToLower().Contains(searchTerm) ||
                        (u.Nombre + " " + u.Apellidos).ToLower().Contains(searchTerm)
                    );

                // Los usuarios normales solamente pueden consultar sus propios datos.
                if (!isAdmin)
                {
                    usersQuery = usersQuery.Where(
                        u => u.IdUser == currentUserId
                    );
                }

                var matchingUsers = await usersQuery
                    .Select(u => new
                    {
                        u.IdUser,
                        u.Nombre,
                        u.Apellidos
                    })
                    .Take(2)
                    .ToListAsync(cancellationToken);

                if (matchingUsers.Count == 0)
                {
                    return new
                    {
                        error = "No se encontró un usuario accesible con ese nombre."
                    };
                }

                // Evitar consultas ambiguas.
                if (matchingUsers.Count > 1)
                {
                    return new
                    {
                        message = "Se encontraron varios usuarios. Especifica mejor el nombre."
                    };
                }

                var targetUser = matchingUsers[0];

                // Consultar las tareas relacionadas mediante IdUser.
                var tasks = await _context.TareasUsuario
                    .AsNoTracking()
                    .Where(t => t.IdUser == targetUser.IdUser)
                    .OrderBy(t => t.Id)
                    .Select(t => new AssistantTaskDTO
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Description = t.Description,
                        Status = t.Status
                    })
                    .ToListAsync(cancellationToken);

                return new
                {
                    user = $"{targetUser.Nombre} {targetUser.Apellidos}",
                    totalTasks = tasks.Count,
                    tasks
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al consultar tareas del usuario {UserName}",
                    userName
                );

                return new
                {
                    error = "Ocurrió un error al consultar las tareas."
                };
            }
        }
    }
}
