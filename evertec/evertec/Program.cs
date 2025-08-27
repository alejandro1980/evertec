using evertec.Application.Interfaces;
using evertec.Application.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy
            .WithOrigins("http://localhost:5173") // tu front en React
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Add DbContext (antes de Build)
builder.Services.AddDbContext<EvertecContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Registrar tus servicios de aplicación
builder.Services.AddScoped<ICardService, CardService>();

var app = builder.Build();

app.UseHttpsRedirection();

// Enable Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use CORS
app.UseCors("AllowReactApp");

app.MapControllers();

app.Run();