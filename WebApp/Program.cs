using WebApp.Services;
using WebApp.Services.Interfaces;
using WebApp.Utility;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting.StaticWebAssets;

var builder = WebApplication.CreateBuilder(args);

// load css for testing
if (builder.Environment.IsDevelopment() ||
    builder.Environment.IsEnvironment("Testing"))
{
    StaticWebAssetsLoader.UseStaticWebAssets(
        builder.Environment,
        builder.Configuration);
}


SD.APIBase = builder.Configuration["ServiceUrls:API"];
SD.AuthAPIBase = builder.Configuration["ServiceUrls:AuthAPI"];
SD.MessageAPIBase = builder.Configuration["ServiceUrls:MessageAPI"];

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IBaseService, BaseService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenProvider, TokenProvider>();
builder.Services.AddScoped<IPetService, PetService>();
builder.Services.AddScoped<IPetSightingService, PetSightingService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IMyPetsService, MyPetsService>();
builder.Services.AddScoped<IConversationService, ConversationService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.ExpireTimeSpan = TimeSpan.FromHours(10);
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
    });



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() ||
    app.Environment.IsEnvironment("Testing"))
{
    // Development/Testing
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
