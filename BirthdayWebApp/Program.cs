var builder = WebApplication.CreateBuilder(args);

// Enable Razor Pages
builder.Services.AddRazorPages();

// Enable API documentation
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.MapRazorPages();

app.Run();