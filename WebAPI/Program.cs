//using System.Text.Json.Serialization;
//using Persistence_Layer;
//using Application_Layer;
//using Persistence_Layer.Persistence;
//using Scalar.AspNetCore;
//using WebAPI;

//var builder = WebApplication.CreateBuilder(args);


//builder.Services.AddControllers().AddJsonOptions(options =>
//{
//    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
//});
//builder.Services.AddOpenApi();

//builder.Services.AddHttpContextAccessor();
////
//builder.Services.AddInfrastructure(builder.Configuration);
//builder.Services.AddJwt(builder.Configuration);
//builder.Services.AddEmailConfiguration(builder.Configuration);
//builder.Services.AddApplication();

//var app = builder.Build();

//app.UseExceptionHandler(app.Environment.IsDevelopment() ? "/error-development" : "/error");

//using var scope = app.Services.CreateScope();

//await AutomatedMigration.MigrateAsync(scope.ServiceProvider);

//ApplicationDependencyInjection.RegisterWwwRoot(app.Environment);

//app.MapOpenApi();
//app.MapScalarApiReference("docs", opt =>
//{
//    opt.WithTitle("Documentation");
//});

//app.UseAuthentication();
//app.UseAuthorization();

//app.UseHttpsRedirection();

//app.UseStaticFiles();


//app.MapControllers();

//app.Run();




using System.Text.Json.Serialization;
using Persistence_Layer;
using Application_Layer;
using Persistence_Layer.Persistence;
using Scalar.AspNetCore;
using WebAPI;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddOpenApi();

builder.Services.AddHttpContextAccessor();
//
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwt(builder.Configuration);
builder.Services.AddEmailConfiguration(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

app.UseExceptionHandler(app.Environment.IsDevelopment() ? "/error-development" : "/error");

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

app.UseHttpsRedirection();

app.UseStaticFiles();


app.MapControllers();

app.Run();