using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MinimalApi.Api.Dominio.Entidades;
using MinimalApi.Api.Infraestrutura.Db;

namespace Test.Domain.Entidades;

[TestClass]
public class AdministradorServicoTest
{
    private DbContexto CriarContextoDeTeste()
    {
        var assemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var path = Path.GetFullPath(Path.Combine(assemblyPath ?? "", "..", "..", ".."));

        var builder = new ConfigurationBuilder()
            .SetBasePath(path ?? Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables();

        var configuration = builder.Build();

        return new DbContexto(configuration);
    }

    
    [TestMethod]
    public void TestandoSalvarAdministrador()
    {
        // Arrange
        var context = CriarContextoDeTeste();
        var adm = context.Administradores.FirstOrDefault(a => a.Email == "teste@teste.com");
        if (adm != null)
        {
            context.Administradores.Remove(adm);
            context.SaveChanges();
        }

        adm = new Administrador
        {
            Email = "teste@teste.com",
            Senha = "teste",
            Perfil = "Adm"
        };

        var administradorServico = new AdministradorServico(context);

        // Act
        administradorServico.Incluir(adm);

        // Assert
        Assert.AreEqual(1, administradorServico.Todos(1).Count());
    }
    
    [TestMethod]
    public void TestandoBuscaPorId()
    {
        // Arrange
        var context = CriarContextoDeTeste();
        var adm = context.Administradores.FirstOrDefault(a => a.Email == "teste@teste.com");
        if (adm != null)
        {
            context.Administradores.Remove(adm);
            context.SaveChanges();
        }

        adm = new Administrador
        {
            Email = "teste@teste.com",
            Senha = "teste",
            Perfil = "Adm"
        };

        var administradorServico = new AdministradorServico(context);

        // Act
        //administradorServico.Incluir(adm);
        var admDoBanco = administradorServico.BuscaPorId(adm.Id);

        // Assert
        Assert.AreEqual(1, admDoBanco?.Id);
    }
   
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void TestandoDuplicidadeDeEmail()
    {
        //Arrange
        var context = CriarContextoDeTeste();
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        var adm = new Administrador
        {
            Email = "teste@teste.com",
            Senha = "teste",
            Perfil = "Adm"
        };

        var administradorServico = new AdministradorServico(context);
        // Act
        //administradorServico.Incluir(adm);

        //Assert
        //administradorServico.Incluir(adm);
    }
    
}