using MessagingApi.Data;
using MessagingApi.Services.Interfaces;
using MessagingApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using SQLitePCL;
using Infrastructure.Extentions;
using Infrastructure.Helpers; 
using Swashbuckle.AspNetCore.SwaggerGen;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddHttpClient("AuthApi", client =>
{
    var authApiUrl = builder.Configuration["ServiceUrls:AuthAPI"];
    if (!Uri.TryCreate(authApiUrl, UriKind.Absolute, out var authApiUri))
    {
        throw new InvalidOperationException("ServiceUrls:AuthAPI must be configured as an absolute URL");
    }

    client.BaseAddress = authApiUri;
});

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

Batteries.Init();

builder.AddAppAuthentication();
builder.Services.AddAuthorization();


builder.Services.AddScoped<IConversationService, ConversationService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ForwardUserTokenHandler>();

builder.Services.AddHttpClient("AuthApi", client =>
{
    var url = builder.Configuration["ServiceUrls:AuthAPI"]
        ?? throw new InvalidOperationException("ServiceUrls:AuthAPI is missing.");

    client.BaseAddress = new Uri(url);
})
.AddHttpMessageHandler<ForwardUserTokenHandler>();

builder.Services.AddScoped<IMessagingService, MessagingService>();

builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
    //app.UseSwaggerUI(options => // UseSwaggerUI is called only in Development.
    //{
    //    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    //    options.RoutePrefix = string.Empty;
    //}
    //);
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

if (/*!app.Environment.IsDevelopment() &&*/
    !app.Environment.IsEnvironment("Testing"))
{
    ApplyMigrations(app);
}
app.Run();

void ApplyMigrations(IApplicationBuilder app)
{
    using (var scope = app.ApplicationServices.CreateScope())
    {
        var _db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (_db.Database.GetPendingMigrations().Count() > 0)
        {
            _db.Database.Migrate();
        }
    }
}
