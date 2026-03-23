using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TimeTracking.Application.Interfaces.Services;
using TimeTracking.Infrastructure.Identity;
namespace TimeTracking.Infrastructure.Services;
public class TokenService : ITokenService
{
    private readonly IConfiguration _config;
    private readonly UserManager<ApplicationUser> _userManager;
    public TokenService(IConfiguration config, UserManager<ApplicationUser> userManager) { _config=config; _userManager=userManager; }
    public string GenerateAccessToken(Guid userId, string email, string firstName, string lastName, string role, IList<string> roles)
    {
        var claims=new List<Claim> { new(ClaimTypes.NameIdentifier,userId.ToString()), new(ClaimTypes.Email,email), new(ClaimTypes.GivenName,firstName), new(ClaimTypes.Surname,lastName), new("role",role), new(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()) };
        foreach(var r in roles) claims.Add(new Claim(ClaimTypes.Role,r));
        var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var token=new JwtSecurityToken(issuer:_config["Jwt:Issuer"],audience:_config["Jwt:Audience"],claims:claims,expires:DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:ExpiryMinutes"]??"60")),signingCredentials:new SigningCredentials(key,SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public string GenerateRefreshToken() { var b=new byte[64]; using var rng=RandomNumberGenerator.Create(); rng.GetBytes(b); return Convert.ToBase64String(b); }
    public async Task<string> GeneratePasswordResetTokenAsync(string email) { var user=await _userManager.FindByEmailAsync(email)??throw new Exception("Not found"); return await _userManager.GeneratePasswordResetTokenAsync(user); }
    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        try { var p=new JwtSecurityTokenHandler().ValidateToken(token,new TokenValidationParameters{ValidateAudience=false,ValidateIssuer=false,ValidateLifetime=false,ValidateIssuerSigningKey=true,IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!))},out var sec); if(sec is not JwtSecurityToken jwt||!jwt.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,StringComparison.InvariantCultureIgnoreCase)) return null; return p; } catch { return null; }
    }
}
