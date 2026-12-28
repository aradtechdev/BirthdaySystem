using BirthdayService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHostedService<Worker>();

builder.Host.UseWindowsService();

var host = builder.Build();

var startTime = DateTimeOffset.Now;

host.MapGet("/api/time", () => new
{
    now = DateTimeOffset.Now,
    uptime = DateTimeOffset.Now - startTime
}
 );


host.Run("http://localhost:5100");


