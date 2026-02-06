using VeiculosApi.Domain.Entities;

namespace VeiculosApi.Application.Abstractions;

public interface IAuthService
{
    string GerarToken(Usuario usuario);
}
