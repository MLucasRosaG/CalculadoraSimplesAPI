var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(); // Adiciona suporte a controladores

// Adicione o CORS aqui
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
    builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use o middleware CORS aqui
app.UseCors("AllowAllOrigins");

app.UseHttpsRedirection();

app.UseAuthorization(); // Certifique-se de que essa linha está presente para autorização (mesmo se não estiver usando)

app.MapControllers(); // Mapeia os controladores

app.Run();