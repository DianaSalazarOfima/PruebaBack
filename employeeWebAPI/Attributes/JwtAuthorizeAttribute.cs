using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OfimaiaAPI.Services;
using System.Net;

namespace OfimaiaAPI.Attributes
{
    /// <summary>
    /// Atributo para autorización JWT con roles específicos
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class JwtAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _requiredRoles;

        public JwtAuthorizeAttribute(params string[] roles)
        {
            _requiredRoles = roles ?? new string[0];
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // Obtener el servicio de autorización JWT
            var jwtAuthService = context.HttpContext.RequestServices
                .GetService<JwtAuthorizationService>();

            if (jwtAuthService == null)
            {
                context.Result = new JsonResult(new { error = "Servicio de autorización no disponible" })
                {
                    StatusCode = (int)HttpStatusCode.InternalServerError
                };
                return;
            }

            // Extraer token del header
            var token = jwtAuthService.ExtractTokenFromHeader(context.HttpContext);

            if (string.IsNullOrEmpty(token))
            {
                context.Result = new JsonResult(new { error = "Token JWT requerido" })
                {
                    StatusCode = (int)HttpStatusCode.Unauthorized
                };
                return;
            }

            // Validar token y obtener información del usuario
            var userInfo = jwtAuthService.GetUserInfo(token);
            if (userInfo == null)
            {
                context.Result = new JsonResult(new { error = "Token JWT inválido o expirado" })
                {
                    StatusCode = (int)HttpStatusCode.Unauthorized
                };
                return;
            }

            // Verificar roles si se especificaron
            if (_requiredRoles.Length > 0)
            {
                var userRole = userInfo.Role ?? "";
                var hasRequiredRole = _requiredRoles.Any(role => 
                    string.Equals(userRole, role, StringComparison.OrdinalIgnoreCase));

                if (!hasRequiredRole)
                {
                    context.Result = new JsonResult(new 
                    { 
                        error = "Acceso denegado", 
                        message = $"Se requiere uno de los siguientes roles: {string.Join(", ", _requiredRoles)}" 
                    })
                    {
                        StatusCode = (int)HttpStatusCode.Forbidden
                    };
                    return;
                }
            }

            // Agregar información del usuario al contexto para uso en el controlador
            context.HttpContext.Items["UserId"] = userInfo.UserId;
            context.HttpContext.Items["UserEmail"] = userInfo.Email;
            context.HttpContext.Items["UserRole"] = userInfo.Role;
            context.HttpContext.Items["UserInfo"] = userInfo;
        }
    }

    /// <summary>
    /// Atributo específico para requerir rol de administrador
    /// </summary>
    public class RequireAdminAttribute : JwtAuthorizeAttribute
    {
        public RequireAdminAttribute() : base("Admin", "Administrator") { }
    }

    /// <summary>
    /// Atributo específico para requerir rol de manager o superior
    /// </summary>
    public class RequireManagerAttribute : JwtAuthorizeAttribute
    {
        public RequireManagerAttribute() : base("Admin", "Administrator", "Manager") { }
    }

    /// <summary>
    /// Atributo para cualquier usuario autenticado (sin restricción de rol)
    /// </summary>
    public class RequireAuthAttribute : JwtAuthorizeAttribute
    {
        public RequireAuthAttribute() : base() { }
    }
}
