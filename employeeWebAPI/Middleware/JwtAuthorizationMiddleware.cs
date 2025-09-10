using OfimaiaAPI.Services;
using System.Net;
using System.Text.Json;

namespace OfimaiaAPI.Middleware
{
    public class JwtAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly JwtAuthorizationService _jwtAuthService;
        private readonly ILogger<JwtAuthorizationMiddleware> _logger;

        // Endpoints que no requieren autenticación
        private readonly HashSet<string> _publicEndpoints = new(StringComparer.OrdinalIgnoreCase)
        {
            "/api/user/login",
            "/api/user/register",
            "/api/health",
            "/swagger",
            "/swagger/index.html"
        };

        public JwtAuthorizationMiddleware(
            RequestDelegate next, 
            JwtAuthorizationService jwtAuthService,
            ILogger<JwtAuthorizationMiddleware> logger)
        {
            _next = next;
            _jwtAuthService = jwtAuthService;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";

            // Permitir endpoints públicos
            if (IsPublicEndpoint(path))
            {
                await _next(context);
                return;
            }

            // Verificar si es una API que requiere autenticación
            if (path.StartsWith("/api/"))
            {
                var token = _jwtAuthService.ExtractTokenFromHeader(context);

                if (string.IsNullOrEmpty(token))
                {
                    await HandleUnauthorized(context, "Token JWT requerido");
                    return;
                }

                var userInfo = _jwtAuthService.GetUserInfo(token);
                if (userInfo == null)
                {
                    await HandleUnauthorized(context, "Token JWT inválido o expirado");
                    return;
                }

                // Agregar información del usuario al contexto
                context.Items["UserId"] = userInfo.UserId;
                context.Items["UserEmail"] = userInfo.Email;
                context.Items["UserRole"] = userInfo.Role;
                context.Items["UserInfo"] = userInfo;

                // Verificar si el token está próximo a expirar
                if (_jwtAuthService.IsTokenNearExpiration(token))
                {
                    var remainingMinutes = _jwtAuthService.GetTokenRemainingMinutes(token);
                    context.Response.Headers.Add("X-Token-Warning", 
                        $"Token expira en {remainingMinutes:F0} minutos");
                    
                    _logger.LogWarning("Token próximo a expirar para usuario {Email}. Tiempo restante: {Minutes} minutos", 
                        userInfo.Email, remainingMinutes);
                }

                _logger.LogInformation("Usuario autenticado: {Email} con rol {Role}", 
                    userInfo.Email, userInfo.Role);
            }

            await _next(context);
        }

        private bool IsPublicEndpoint(string path)
        {
            return _publicEndpoints.Any(endpoint => 
                path.StartsWith(endpoint, StringComparison.OrdinalIgnoreCase));
        }

        private async Task HandleUnauthorized(HttpContext context, string message)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";

            var response = new
            {
                error = "Unauthorized",
                message = message,
                timestamp = DateTime.UtcNow,
                path = context.Request.Path.Value
            };

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(jsonResponse);

            _logger.LogWarning("Acceso no autorizado a {Path}: {Message}", 
                context.Request.Path.Value, message);
        }
    }

    /// <summary>
    /// Extensión para registrar el middleware JWT
    /// </summary>
    public static class JwtAuthorizationMiddlewareExtensions
    {
        public static IApplicationBuilder UseJwtAuthorization(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<JwtAuthorizationMiddleware>();
        }
    }
}
