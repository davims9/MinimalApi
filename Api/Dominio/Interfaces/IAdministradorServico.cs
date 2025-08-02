using MinimalApi.Api.Dominio.DTOs;
using MinimalApi.Api.Dominio.Entidades;

namespace MinimalApi.Api.Dominio.Interfaces
{
    public interface IAdministradorServico
    {
        Administrador? Login(LoginDTO loginDTO);
        Administrador Incluir(Administrador administrador);
        Administrador? BuscaPorId(int id);
        List<Administrador> Todos(int? pagina);
    }
}
