
using VeiculosApi.Domain.Entities;

namespace VeiculosApi.Application.Abstractions
{
    public interface IJwtTokenGenerator
    {
        string Generate(Usuario usuario);
    }
}
