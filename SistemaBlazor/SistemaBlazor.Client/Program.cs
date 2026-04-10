using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SistemaBlazor.Client.EnrollmentService;
using SistemaBlazor.Client.ParticipantService;
using SistemaBlazor.Service;


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7027/")
});

builder.Services.AddScoped<ServiceEvent>();

builder.Services.AddScoped<EnrollmentService>();

builder.Services.AddScoped<ParticipantService>();

await builder.Build().RunAsync();
