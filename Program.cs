using XavierAlcerro_20221930056.Services.Application;
using XavierAlcerro_20221930056.Services.Domain;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IVideojuegoValidationService, VideojuegoValidationService>();
builder.Services.AddScoped<IVideojuegoService, VideojuegoService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();