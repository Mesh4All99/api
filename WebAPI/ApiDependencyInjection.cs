
using System.Net;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace WebAPI;

public static class ApiDependencyInjection
{
    public static void AddRepresentationLayer(this IServiceCollection services, IConfiguration configuration)
    {
        AddJwt(services, configuration);
        AddControllerConfigurations(services);
        AddSwaggerGenService(services);
    }
    
    // use services
    public static void UseRepresentationLayer(this IApplicationBuilder app)
    {
        app.UseSwaggerGenService();
    }
    
    
    private static void AddJwt(this IServiceCollection services, IConfiguration configuration)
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

    private static void AddControllerConfigurations(this IServiceCollection services)
    {
        services.AddControllers(opt =>
        {
            opt.AddDefaultResultConvention();
            // mapping
            opt.AddResultConvention(resultStatusMap => resultStatusMap
                .AddDefaultMap()
                .For(ResultStatus.NotFound,
                    HttpStatusCode.NotFound,
                    resultStatusOptions => resultStatusOptions
                        .With((controller, result) => new ProblemDetails
                            {
                                Title = "لم يتم إجاد المصدر",
                                Status = 404,
                                Detail = result.Errors.FirstOrDefault()
                            }
                        )
                )
                // 400
                .For(ResultStatus.Invalid,
                    HttpStatusCode.BadRequest,
                    options => options.With((controller, result) =>
                        new ValidationProblemDetails(
                            result.ValidationErrors
                                .GroupBy(x => x.Identifier ?? "Error")
                                .ToDictionary(
                                    g => g.Key,
                                    g => g.Select(x => x.ErrorMessage).ToArray()
                                ))
                        {
                            Title = "البيانات غير صالحة",
                            Status = 400,
                            Detail = "يوجد أخطاء في البيانات المدخلة"
                        }))

                // 401
                .For(ResultStatus.Unauthorized,
                    HttpStatusCode.Unauthorized,
                    options => options.With((controller, result) =>
                        new ProblemDetails
                        {
                            Title = "الرجاء تسجيل الدخول",
                            Status = 401,
                            Detail = result.Errors.FirstOrDefault()
                        }))

                // 403
                .For(ResultStatus.Forbidden,
                    HttpStatusCode.Forbidden,
                    options => options.With((controller, result) =>
                        new ProblemDetails
                        {
                            Title = "غير مصرح لك بالوصول إلى المصدر",
                            Status = 403,
                            Detail = result.Errors.FirstOrDefault()
                        }))

                // 500
                .For(ResultStatus.Error,
                    HttpStatusCode.InternalServerError,
                    options => options.With((controller, result) =>
                        new ProblemDetails
                        {
                            Title = "حدث خطأ داخلي",
                            Status = 500,
                            Detail = result.Errors.FirstOrDefault()
                        }))

                // 409
                .For(ResultStatus.Conflict,
                    HttpStatusCode.Conflict,
                    options => options.With((controller, result) =>
                        new ProblemDetails
                        {
                            Title = "تعارض في البيانات",
                            Status = 409,
                            Detail = result.Errors.FirstOrDefault()
                        }))
            );
        }).AddJsonOptions(options => { options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()); });
    }

    private static void AddSwaggerGenService(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "ConnectionPoint Documentation Api", Version = "v1" });
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Please enter a valid JWT token",
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                BearerFormat = "JWT",
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecuritySchemeReference("Bearer"),
                    new List<string>()
                }
            });
        });
    }
    private static void UseSwaggerGenService(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
}
