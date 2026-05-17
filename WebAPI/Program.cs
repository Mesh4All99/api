using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Servers = new List<OpenApiServer>
        {
            new OpenApiServer { Url = "https://10c4a369c99422.lhr.life" }
        };
        return Task.CompletedTask;
    });
});

// services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddRepresentationLayer(builder.Configuration);
builder.Services.AddApplication(builder.Configuration, builder.Environment);

var app = builder.Build();

// use services

using var scope = app.Services.CreateScope();

await AutomatedMigration.MigrateAsync(scope.ServiceProvider);

app.MapOpenApi();

app.MapScalarApiReference("docs", opt =>
{
    opt.WithTitle("NexCash API Documentation")
       .WithTheme(ScalarTheme.DeepSpace)
       .WithDefaultHttpClient(ScalarTarget.Http, ScalarClient.Http11);
});

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();


app.Urls.Add("http://0.0.0.0:5000");

app.Run();
