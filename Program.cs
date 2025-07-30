using MinimalApi.Dominio.DTOs;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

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




