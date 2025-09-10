using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using OfimaiaAPI.Models;

namespace OfimaiaAPI.Services
{
    public class JwtAuthorizationService
    {
        private readonly IConfiguration _configuration;
        private readonly JwtService _jwtService;

        public JwtAuthorizationService(IConfiguration configuration, JwtService jwtService)
        {
            _configuration = configuration;
            _jwtService = jwtService;
        }

        /// <summary>
        /// Extrae el token JWT del header Authorization
        /// </summary>
        public string? ExtractTokenFromHeader(HttpContext context)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                return authHeader.Substring("Bearer ".Length).Trim();
            }
            return null;
        }

        /// <summary>
        /// Valida si el usuario tiene el rol requerido
        /// </summary>
        public bool HasRole(ClaimsPrincipal user, string requiredRole)
        {
            var userRole = user.FindFirst("role")?.Value;
            return string.Equals(userRole, requiredRole, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Valida si el usuario tiene alguno de los roles requeridos
        /// </summary>
        public bool HasAnyRole(ClaimsPrincipal user, params string[] requiredRoles)
        {
            var userRole = user.FindFirst("role")?.Value;
            return requiredRoles.Any(role => string.Equals(userRole, role, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Obtiene información del usuario desde el token
        /// </summary>
        public UserTokenInfo? GetUserInfo(string token)
        {
            var principal = _jwtService.ValidateToken(token);
            if (principal == null) return null;

            return new UserTokenInfo
            {
                UserId = principal.FindFirst("userId")?.Value,
                Email = principal.FindFirst("email")?.Value,
                Role = principal.FindFirst("role")?.Value,
                Claims = principal.Claims.ToDictionary(c => c.Type, c => c.Value)
            };
        }

        /// <summary>
        /// Verifica si el token está próximo a expirar (dentro de los próximos 30 minutos)
        /// </summary>
        public bool IsTokenNearExpiration(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jsonToken = tokenHandler.ReadJwtToken(token);
                
                var expirationTime = jsonToken.ValidTo;
                var currentTime = DateTime.UtcNow;
                var timeUntilExpiration = expirationTime - currentTime;

                return timeUntilExpiration.TotalMinutes <= 30;
            }
            catch
            {
                return true; // Si hay error, considerar que está próximo a expirar
            }
        }

        /// <summary>
        /// Obtiene el tiempo restante del token en minutos
        /// </summary>
        public double GetTokenRemainingMinutes(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jsonToken = tokenHandler.ReadJwtToken(token);
                
                var expirationTime = jsonToken.ValidTo;
                var currentTime = DateTime.UtcNow;
                var timeUntilExpiration = expirationTime - currentTime;

                return timeUntilExpiration.TotalMinutes;
            }
            catch
            {
                return 0;
            }
        }
    }

    /// <summary>
    /// Información del usuario extraída del token JWT
    /// </summary>
    public class UserTokenInfo
    {
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public Dictionary<string, string> Claims { get; set; } = new();
    }

    /// <summary>
    /// Atributo personalizado para requerir roles específicos
    /// </summary>
    public class RequireRoleAttribute : Attribute, IAuthorizationRequirement
    {
        public string[] RequiredRoles { get; }

        public RequireRoleAttribute(params string[] roles)
        {
            RequiredRoles = roles;
        }
    }

    /// <summary>
    /// Handler para el atributo RequireRole
    /// </summary>
    public class RequireRoleHandler : AuthorizationHandler<RequireRoleAttribute>
    {
        private readonly JwtAuthorizationService _jwtAuthService;

        public RequireRoleHandler(JwtAuthorizationService jwtAuthService)
        {
            _jwtAuthService = jwtAuthService;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            RequireRoleAttribute requirement)
        {
            if (_jwtAuthService.HasAnyRole(context.User, requirement.RequiredRoles))
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }

            return Task.CompletedTask;
        }
    }
}
