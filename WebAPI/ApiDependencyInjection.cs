using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI;

public static class ApiDependencyInjection
{
    public static void AddJwt(this IServiceCollection services, IConfiguration configuration)
    {
        var secretKey = configuration.GetValue<string>("JwtConfig:Secret");

        var key = Encoding.ASCII.GetBytes(secretKey!);
        services.AddAuthorization();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidIssuer =  configuration["JwtConfig:ValidIssuer"],
                    ValidAudience =  configuration["JwtConfig:ValidAudiences"],
                    ValidateLifetime =  true,
                    ValidateIssuer = true,
                    ValidateAudience = true
                };
            });
    }
}