using Microsoft.EntityFrameworkCore;
using MinimalApi.Dominio.DTOs;
using MinimalApi.Infraestrutura.Db;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DbContexto>(options =>
{
    options.UseMySql(builder.Configuration.GetConnectionString("MySql"), ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("MySql")));
});

var app = builder.Build();



app.MapPost("/login", (LoginDTO loginDTO)=> 
{ 
    if (loginDTO.Email == "adm@teste.com" && loginDTO.Senha == "123456") 
    {
        return Results.Ok("Login efetuado com sucesso");
    }
    return Results.Json(
    new { mensagem = "Credenciais inválidas" },
    statusCode: StatusCodes.Status401Unauthorized);
});

app.Run();




