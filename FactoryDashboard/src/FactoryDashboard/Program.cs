using FactoryDashboard;
using FactoryDashboard.Components;
using FactoryDashboard.Factory;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.Configure<FactoryOptions>(builder.Configuration.GetSection("Factory"));
builder.Services.Configure<LoginOptions>(builder.Configuration.GetSection("Login"));
builder.Services.AddSingleton<Products>();
builder.Services.AddAuthorization();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(cookie =>
{
    cookie.LoginPath = "/login";
    cookie.Cookie.Name = "FactoryDashboard"; // Every app on localhost shares its cookies, whatever the port.
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/pictures/{product}/{job}/{**name}", (string product, string job, string name, Products products) =>
    products.Find(product)?.Jobs.PicturePath(job, name) is { } path ? Results.File(path, "image/png") : Results.NotFound()).RequireAuthorization();
app.MapGet("/logout", async (HttpContext context) =>
{
    await context.SignOutAsync();
    return Results.Redirect("/login");
});
app.MapRazorComponents<App>().AddInteractiveServerRenderMode().RequireAuthorization();

app.Run();
