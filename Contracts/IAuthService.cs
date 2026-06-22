using ApiPedidos.Dtos.Request;
using ApiPedidos.Dtos.Response;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;

namespace ApiPedidos.Contracts
{
    public interface IAuthService
    {
        Task<LoginResponse?> Login(LoginRequest request);
        Task<string?> GerarToken(IdentityUser user);
        Task<LoginResponse?> RenovarToken(RefreshTokenRequest request);

        Task<LoginResponse> GerarTokenUsuario(IdentityUser usuario);
    }
}
