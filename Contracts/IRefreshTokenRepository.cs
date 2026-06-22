using ApiPedidos.Entities;
using ApiPedidos.Infrastructure.Data;

namespace ApiPedidos.Contracts
{
    public interface IRefreshTokenRepository
    {
        // 1. Salva o token que o AuthService gerou
        Task AdicionarAsync(RefreshToken refreshToken);

        // 2. Busca o token no banco através da string (Essencial para a renovação)
        Task<RefreshToken?> ObterPorTokenAsync(string token);

        // 3. Atualiza o token (Para quando formos alterar o Revogado = true)
        Task AtualizarAsync(RefreshToken refreshToken);

        // 4. BÔNUS SÊNIOR: Apaga todos os tokens de um usuário (Aquele botão "Deslogar de todos os aparelhos")
        Task DeletarTodosDoUsuarioAsync(string userId);
    }
}
