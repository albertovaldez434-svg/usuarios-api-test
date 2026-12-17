using AI_Service.Services.Assitant;
using AI_Service.Services.Assitant.Interfaces;
using AI_Service.Services.Ollama;
using AI_Service.Services.Ollama.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WSTestJSON_API.Data;
using WSTestJSON_API.Services;

var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddDbContext<APIDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDbContext<APIDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
//var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
//builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddHttpClient();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins(
            "http://localhost",
            "https://localhost",
            "http://localhost:8100",
            "https://localhost:8100",
            "capacitor://localhost",
            "ionic://localhost",
            "http://192.168.0.39",
            "https://usuarios-kanban-demo.web.app",
            "https://usuarios-kanban-demo.firebaseapp.com",
            "https://usuarios-test.onrender.com"
        )
        .AllowAnyHeader()
        .AllowAnyMethod();
    });

});

builder.Services.AddOpenApi();
builder.Services.Configure<OllamaOptions>(
    builder.Configuration.GetSection("Ollama")
);

builder.Services.AddScoped<IjwtService, jwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUploadImgService, UploadImgService>();
builder.Services.AddScoped<IRestorePsw, restorePsw>();
builder.Services.AddScoped<IAssistantService, AssistantService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],

                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
            };
        });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanReadUsuarios", policy =>
    {
        policy.RequireClaim("permission", "usuario.read");
    });
});

builder.Services.AddHttpClient<IOllamaService, OllamaService>((serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<OllamaOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromMinutes(5);
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
