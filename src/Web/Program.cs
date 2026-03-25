using JasperFx;
using JasperFx.Resources;
using Wolverine;

args = [.. args, "evil"];
Console.WriteLine($"Args: {string.Join(" ", args)}");

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWolverine().UseResourceSetupOnStartup();

var app = builder.Build();

app.MapGet("test", () => "Hello");

await app.RunJasperFxCommands(args);
