using CrmApp;
using CrmApp.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<INoteRepository, NoteRepository>();
builder.Services.AddScoped<ICrmService, CrmService>();
builder.Services.AddScoped<IMailService, MailService>();

builder.Services.AddScoped<DealStatistics>();

builder.Services.AddKeyedScoped<IPriceRule, StandardPriceRule>("defaultRule");
builder.Services.AddScoped<IPriceRule, StandardPriceRule>(); 
builder.Services.AddScoped<IPriceRule, PremiumPriceRule>();
builder.Services.AddScoped<IPriceRule, VipPriceRule>();
builder.Services.AddScoped<Pricing>();
builder.Services.AddScoped<ValidationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
