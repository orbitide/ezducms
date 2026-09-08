using EzduCms.Admin;
using EzduCms.Api.Endpoints;
using EzduCms.Blog;
using EzduCms.Framework;
using EzduCms.Framework.Modules;

var builder = WebApplication.CreateBuilder(args);

IModule[] modules =
[
    new AdminModule(),
    new BlogModule(),
];

builder.Services.AddOpenApi();
builder.Services.AddFramework(builder.Configuration);
builder.Services.AddModules(builder.Configuration, modules);

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors(FrameworkServiceCollectionExtensions.ClientCorsPolicy);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health/live");
app.MapSystemEndpoints(modules);
app.MapModules(modules);

app.Run();

public partial class Program;
