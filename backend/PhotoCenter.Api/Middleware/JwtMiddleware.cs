// Middleware/JwtMiddleware.cs
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using PhotoCenter.Api.Helpers;
using System.Linq;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Middleware
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        
        public JwtMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }
        
        public async Task Invoke(HttpContext context)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            var token = authHeader?.Split(" ").Last();
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                var jwtKey = _configuration["Jwt:Key"];
                if (!string.IsNullOrWhiteSpace(jwtKey))
                {
                    var principal = JwtHelper.ValidateToken(token, jwtKey);
                    if (principal != null)
                    {
                        context.User = principal;
                    }
                }
            }
            
            await _next(context);
        }
    }
}