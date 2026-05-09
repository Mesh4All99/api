var builder = WebApplication.CreateBuilder(args);

// 1. ≈⁄œ«œ«  «·‹ Controllers Ê«·‹ JSON
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// 2.  ›⁄Ì· «·‹ CORS ··—»ÿ „⁄ Flutter ÊÊ«ÃÂ… Scalar
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 3. ≈⁄œ«œ OpenApi „⁄  ÕœÌœ —«»ÿ «·‰›ﬁ «·ÃœÌœ »‹ HTT PS
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Servers = new List<OpenApiServer>
        {
            //  „  ÕœÌÀ «·—«»ÿ »‰«¡ ⁄·Ï ¬Œ— —”«·… „‰ﬂ
            new OpenApiServer { Url = "https://f9f22afa1c16a0.lhr.life" }
        };
        return Task.CompletedTask;
    });
});

// services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwt(builder.Configuration);
builder.Services.AddEmailConfiguration(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

using var scope = app.Services.CreateScope();
await AutomatedMigration.MigrateAsync(scope.ServiceProvider);

ApplicationDependencyInjection.RegisterWwwRoot(app.Environment);

app.MapOpenApi();

// 5. ≈⁄œ«œ Ê«ÃÂ… Scalar „⁄ œ⁄„ «·‹ HTTPS Ê«·‘ﬂ· «·ÃœÌœ
app.MapScalarApiReference("docs", opt =>
{
    opt.WithTitle("NexCash API Documentation")
       .WithTheme(ScalarTheme.DeepSpace)
       .WithDefaultHttpClient(ScalarTarget.Http, ScalarClient.Http11);
});

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.MapControllers();

// 6.  ÕœÌœ «·„‰›– 5000 ·Ìÿ«»ﬁ √„— «·‹ SSH
//  √ﬂœ „‰ ≈€·«ﬁ √Ì »—‰«„Ã ¬Œ— Ì” Œœ„ Â–« «·„‰›– ﬁ»· «· ‘€Ì·
app.Urls.Add("http://0.0.0.0:5000");

app.Run();