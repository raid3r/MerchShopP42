using Microsoft.AspNetCore.Identity;
using MerchShopP42.Models;
using System.IdentityModel.Tokens.Jwt;

namespace MerchShopP42.Services;

public class TokenService(
    IConfiguration configuration,
    UserManager<AppUser> userManager
    )
{

    public async Task<string> GenerateTokenAsync(AppUser user)
    {
        // Створюэто дані для токена (claims)
        var claims = new List<System.Security.Claims.Claim>
        {
            // ід корстиувача
            new System.Security.Claims.Claim(JwtRegisteredClaimNames.Sub, user.Id),
            // електронну пошту
            new System.Security.Claims.Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),

            new System.Security.Claims.Claim("DisplayName", user.DisplayName ?? string.Empty),
            // унікальний ідентифікатор токена
            new System.Security.Claims.Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        // Додати ролі користувача як claims
        var roles = await userManager.GetRolesAsync(user); // Admin, User, Manager, ...
        foreach (var role in roles)
        {
            claims.Add(new System.Security.Claims.Claim("role", role));
        }

        // Створюємо ключ для підпису токена + час дії токена
        var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        // Термін дії токена з конфігурації
        var expiresAt = DateTime.UtcNow.AddMinutes(double.Parse(configuration["Jwt:LifetimeMinutes"]!));

        // Створюємо токен
        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(
                key, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}
