using Redax.Domain;
using Redax.Web.Components;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddLogging();
builder.Services.AddControllers();
builder.Services.AddHttpClient();

builder.Host.UseSerilog((ctx, cfg) =>
{
    cfg.WriteTo.Debug();
    cfg.WriteTo.Console();
});

builder.Services
    .AddSingleton<IRedactorFileRunner, RedactorFileRunner>()
    .AddScoped(_ => new Redactor(_.GetRequiredService<IRedactorFileRunner>(), builder.Configuration["SanitizedOutputDirectory"]!.ToString(), _.GetRequiredService<ILogger<Redactor>>()));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
