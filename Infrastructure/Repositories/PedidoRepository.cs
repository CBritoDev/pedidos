using ApiPedidos.Contracts;
using ApiPedidos.Entities;
using ApiPedidos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiPedidos.Infrastructure.Repositories
{
    public class PedidoRepository(AppDbContext _context) : IPedidoRepository
    {
        public async Task<Pedido> CriarPedido(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);

            await _context.SaveChangesAsync();

            return pedido;
        }

        public async Task DeletarPedido(Pedido pedido)
        {
            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task<Pedido?> GetPedidoAsync(Guid id)
        {
            return await _context.Pedidos.Where(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<(IEnumerable<Pedido>, int Total)> GetPedidosPorClienteAsync(string clientId, int numeroDaPagina, int tamanhoDaPagina, decimal? valorMinimo, string? ordenarPor)
        {
            var query = _context.Pedidos.Where(p => p.ClienteId == clientId);

            if (valorMinimo.HasValue)
                query = query.Where(p => p.Valor >= valorMinimo);

            if (!string.IsNullOrEmpty(ordenarPor))
            {
                if(ordenarPor.Equals("maior_preco",StringComparison.OrdinalIgnoreCase))
                    query =  query.OrderByDescending(p => p.Valor);

                else if(ordenarPor.Equals("menor_preco", StringComparison.OrdinalIgnoreCase))
                    query = query.OrderBy(p => p.Valor);
            }

            int total = await query.CountAsync();

            var pagina =  await query
                .Skip((numeroDaPagina - 1) * tamanhoDaPagina)
                .Take(tamanhoDaPagina)
                .ToListAsync();

            return (pagina, total);
        }
    }
}
