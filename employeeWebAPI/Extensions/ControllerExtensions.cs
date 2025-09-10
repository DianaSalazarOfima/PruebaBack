using Microsoft.AspNetCore.Mvc;
using OfimaiaAPI.Services;

namespace OfimaiaAPI.Extensions
{
    /// <summary>
    /// Extensiones para controladores para facilitar el acceso a información del usuario JWT
    /// </summary>
    public static class ControllerExtensions
    {
        /// <summary>
        /// Obtiene el ID del usuario actual desde el contexto JWT
        /// </summary>
        public static string? GetCurrentUserId(this ControllerBase controller)
        {
            return controller.HttpContext.Items["UserId"]?.ToString();
        }

        /// <summary>
        /// Obtiene el email del usuario actual desde el contexto JWT
        /// </summary>
        public static string? GetCurrentUserEmail(this ControllerBase controller)
        {
            return controller.HttpContext.Items["UserEmail"]?.ToString();
        }

        /// <summary>
        /// Obtiene el rol del usuario actual desde el contexto JWT
        /// </summary>
        public static string? GetCurrentUserRole(this ControllerBase controller)
        {
            return controller.HttpContext.Items["UserRole"]?.ToString();
        }

        /// <summary>
        /// Obtiene la información completa del usuario actual desde el contexto JWT
        /// </summary>
        public static UserTokenInfo? GetCurrentUserInfo(this ControllerBase controller)
        {
            return controller.HttpContext.Items["UserInfo"] as UserTokenInfo;
        }

        /// <summary>
        /// Verifica si el usuario actual tiene un rol específico
        /// </summary>
        public static bool HasRole(this ControllerBase controller, string role)
        {
            var userRole = controller.GetCurrentUserRole();
            return string.Equals(userRole, role, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Verifica si el usuario actual tiene alguno de los roles especificados
        /// </summary>
        public static bool HasAnyRole(this ControllerBase controller, params string[] roles)
        {
            var userRole = controller.GetCurrentUserRole();
            return roles.Any(role => string.Equals(userRole, role, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Verifica si el usuario actual es administrador
        /// </summary>
        public static bool IsAdmin(this ControllerBase controller)
        {
            return controller.HasAnyRole("Admin", "Administrator");
        }

        /// <summary>
        /// Verifica si el usuario actual es manager o superior
        /// </summary>
        public static bool IsManagerOrAbove(this ControllerBase controller)
        {
            return controller.HasAnyRole("Admin", "Administrator", "Manager");
        }

        /// <summary>
        /// Verifica si el usuario actual puede acceder a un recurso específico
        /// (es el propietario del recurso o es administrador)
        /// </summary>
        public static bool CanAccessResource(this ControllerBase controller, string resourceOwnerId)
        {
            var currentUserId = controller.GetCurrentUserId();
            return controller.IsAdmin() || string.Equals(currentUserId, resourceOwnerId, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Obtiene un resultado de acceso denegado estandarizado
        /// </summary>
        public static IActionResult AccessDenied(this ControllerBase controller, string? message = null)
        {
            return controller.StatusCode(403, new
            {
                error = "Acceso denegado",
                message = message ?? "No tienes permisos para realizar esta acción",
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Obtiene un resultado de no autorizado estandarizado
        /// </summary>
        public static IActionResult Unauthorized(this ControllerBase controller, string? message = null)
        {
            return controller.StatusCode(401, new
            {
                error = "No autorizado",
                message = message ?? "Debes iniciar sesión para acceder a este recurso",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
