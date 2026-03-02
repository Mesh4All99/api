using System.Text;
using Domain_Layer.Entities;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Application_Layer.Helper;

public class JwtHelper
{
    public static string AccessToken(User user, IConfiguration conf)
    {
        var secretKey = conf["JwtConfig:Secret"];
        var key = Encoding.ASCII.GetBytes(secretKey!);
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor()
        {
            Subject = new ClaimsIdentity([
                new Claim(JwtRegisteredClaimNames.NameId, user.Id),
                new Claim(JwtRegisteredClaimNames.Name, user.UserName!),
                new Claim(ClaimTypes.Role, user.Role.Name!),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!)
            ]),
            Expires =  DateTime.UtcNow.AddMinutes(conf.GetValue<int>("JwtConfig:ExpireMinutes")),
            Issuer =  conf["JwtConfig:ValidIssuer"],
            Audience = conf["JwtConfig:ValidAudiences"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        
        return tokenHandler.WriteToken(token);
    }

    public string RefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }
}