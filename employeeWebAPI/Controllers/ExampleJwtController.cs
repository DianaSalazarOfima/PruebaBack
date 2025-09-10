using Microsoft.AspNetCore.Mvc;
using OfimaiaAPI.Attributes;
using OfimaiaAPI.Extensions;
using OfimaiaAPI.Services;

namespace OfimaiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExampleJwtController : ControllerBase
    {
        private readonly JwtAuthorizationService _jwtAuthService;

        public ExampleJwtController(JwtAuthorizationService jwtAuthService)
        {
            _jwtAuthService = jwtAuthService;
        }

        /// <summary>
        /// Endpoint público - no requiere autenticación
        /// </summary>
        [HttpGet("public")]
        public IActionResult GetPublicData()
        {
            return Ok(new { message = "Este es un endpoint público", timestamp = DateTime.UtcNow });
        }

        /// <summary>
        /// Endpoint que requiere cualquier usuario autenticado
        /// </summary>
        [HttpGet("protected")]
        [RequireAuth]
        public IActionResult GetProtectedData()
        {
            var userInfo = this.GetCurrentUserInfo();
            return Ok(new 
            { 
                message = "Acceso autorizado",
                user = new
                {
                    id = this.GetCurrentUserId(),
                    email = this.GetCurrentUserEmail(),
                    role = this.GetCurrentUserRole()
                },
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Endpoint que requiere rol de administrador
        /// </summary>
        [HttpGet("admin-only")]
        [RequireAdmin]
        public IActionResult GetAdminData()
        {
            return Ok(new 
            { 
                message = "Solo administradores pueden ver esto",
                adminUser = this.GetCurrentUserEmail(),
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Endpoint que requiere rol de manager o superior
        /// </summary>
        [HttpGet("manager-only")]
        [RequireManager]
        public IActionResult GetManagerData()
        {
            return Ok(new 
            { 
                message = "Solo managers y administradores pueden ver esto",
                managerUser = this.GetCurrentUserEmail(),
                role = this.GetCurrentUserRole(),
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Endpoint con roles específicos personalizados
        /// </summary>
        [HttpGet("custom-roles")]
        [JwtAuthorize("Admin", "Manager", "Supervisor")]
        public IActionResult GetCustomRoleData()
        {
            return Ok(new 
            { 
                message = "Acceso para roles específicos",
                allowedRoles = new[] { "Admin", "Manager", "Supervisor" },
                currentRole = this.GetCurrentUserRole(),
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Endpoint que verifica permisos manualmente
        /// </summary>
        [HttpGet("manual-check")]
        [RequireAuth]
        public IActionResult GetWithManualCheck()
        {
            // Verificación manual de permisos
            if (!this.IsManagerOrAbove())
            {
                return this.AccessDenied("Se requiere rol de Manager o superior");
            }

            return Ok(new 
            { 
                message = "Verificación manual de permisos exitosa",
                userRole = this.GetCurrentUserRole(),
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Endpoint que muestra información del token
        /// </summary>
        [HttpGet("token-info")]
        [RequireAuth]
        public IActionResult GetTokenInfo()
        {
            var token = _jwtAuthService.ExtractTokenFromHeader(HttpContext);
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest("No se pudo extraer el token");
            }

            var remainingMinutes = _jwtAuthService.GetTokenRemainingMinutes(token);
            var isNearExpiration = _jwtAuthService.IsTokenNearExpiration(token);

            return Ok(new 
            { 
                tokenInfo = new
                {
                    remainingMinutes = Math.Round(remainingMinutes, 2),
                    isNearExpiration = isNearExpiration,
                    expirationWarning = isNearExpiration ? "Token expira pronto" : "Token válido"
                },
                user = this.GetCurrentUserInfo(),
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Endpoint para verificar acceso a recurso específico
        /// </summary>
        [HttpGet("resource/{resourceId}")]
        [RequireAuth]
        public IActionResult GetResource(string resourceId)
        {
            // Simular que el recurso pertenece a un usuario específico
            var resourceOwnerId = "1"; // En la realidad, esto vendría de la base de datos

            if (!this.CanAccessResource(resourceOwnerId))
            {
                return this.AccessDenied("No tienes permisos para acceder a este recurso");
            }

            return Ok(new 
            { 
                message = "Acceso al recurso autorizado",
                resourceId = resourceId,
                resourceOwnerId = resourceOwnerId,
                currentUserId = this.GetCurrentUserId(),
                isAdmin = this.IsAdmin(),
                timestamp = DateTime.UtcNow
            });
        }
    }
}
