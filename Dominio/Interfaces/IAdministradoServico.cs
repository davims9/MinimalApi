using MinimalApi.Dominio.DTOs;
using MinimalApi.Dominio.Entidades;

namespace MinimalApi.Dominio.Interfaces
{
    public interface IAdministradoServico
    {
        Administrador? Login(LoginDTO loginDTO);
    }
}
