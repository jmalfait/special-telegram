using PaymentApp.Components;
using PaymentApp.Services;

var builder = WebApplication.CreateBuilder(args);

var catalog = builder.Configuration.GetSection("Catalog").Get<Catalog>() ?? new Catalog();
catalog.Validate();
builder.Services.AddSingleton(catalog);
builder.Services.AddSingleton<IPriceCalculationService, PriceCalculationService>();
builder.Services.AddSingleton<IOrderReferenceGenerator, OrderReferenceGenerator>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
