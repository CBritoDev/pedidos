using ApiPedidos.Entities;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ApiPedidos.Contracts
{
    public interface IPedidoRepository
    {
        Task<Pedido> CriarPedido(Pedido pedido);
        Task<(IEnumerable<Pedido>, int Total)> GetPedidosPorClienteAsync(string clientId, int numeroDaPagina, int tamanhoDaPagina, decimal? valorMinimo, string? ordenarPor);
        Task<Pedido?> GetPedidoAsync(Guid id);
        Task DeletarPedido(Pedido pedido);
    }
}
