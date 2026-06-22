using ApiPedidos.Contracts;
using ApiPedidos.Entities;
using ApiPedidos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Immutable;

namespace ApiPedidos.Infrastructure.Repositories
{
    public class RefreshTokenRepository(
        AppDbContext _context) : IRefreshTokenRepository
    {
        public async Task AdicionarAsync(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Update(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task DeletarTodosDoUsuarioAsync(string userId)
        {
            var refreshTokens = await _context.RefreshTokens.Where(r => r.UserId == userId).ToListAsync();

            if(refreshTokens.Count > 0)
            {
                _context.RefreshTokens.RemoveRange(refreshTokens);
                await _context.SaveChangesAsync();
            }

        }

        public async Task<RefreshToken?> ObterPorTokenAsync(string token)
        {
            return await _context.RefreshTokens.Where( r=> r.Token == token).FirstOrDefaultAsync();
        }
    }
}
