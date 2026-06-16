// Helpers/JwtHelper.cs
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PhotoCenter.Api.Helpers
{
    public static class JwtHelper
    {
        public static ClaimsPrincipal? ValidateToken(string token, string secretKey)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
            }
            
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                return null;
            }
            
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secretKey);
            
            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out _);
                
                return principal;
            }
            catch
            {
                return null;
            }
        }
    }
}