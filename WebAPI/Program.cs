
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddOpenApi();

// services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwt(builder.Configuration);
builder.Services.AddEmailConfiguration(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly, includeInternalTypes: true);

var app = builder.Build();

using var scope = app.Services.CreateScope();

await AutomatedMigration.MigrateAsync(scope.ServiceProvider);


ApplicationDependencyInjection.RegisterWwwRoot(app.Environment);

app.MapOpenApi();
app.MapScalarApiReference("docs", opt =>
{
    opt.WithTitle("Documentation");
});

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();


app.MapControllers();

app.Run();
