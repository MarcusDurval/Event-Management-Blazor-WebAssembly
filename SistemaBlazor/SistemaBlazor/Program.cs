using SistemaBlazor.Client.EnrollmentPages;
using SistemaBlazor.Client.EnrollmentService;
using SistemaBlazor.Client.EventPages;
using SistemaBlazor.Client.ParticipantService;
using SistemaBlazor.Components;
using SistemaBlazor.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7027/")
});

builder.Services.AddScoped<ServiceEvent>();
builder.Services.AddScoped<EnrollmentService>();
builder.Services.AddScoped<ParticipantService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(SistemaBlazor.Client._Imports).Assembly);

app.Run();
