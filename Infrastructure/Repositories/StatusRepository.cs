using ApiPedidos.Contracts;
using ApiPedidos.Entities;
using ApiPedidos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiPedidos.Infrastructure.Repositories
{
    public class StatusRepository(AppDbContext _context) : IStatusRepository
    {
        public async Task<StatusPedido> AdicionarStatus(StatusPedido status)
        {
            if (string.IsNullOrEmpty(status.Status))
                throw new ArgumentException("O campo Status não pode ser vazio.");

            _context.StatusPedidos.Add(status);
            await _context.SaveChangesAsync();

            return status;
        }

        public async Task<IEnumerable<StatusPedido>> ListarStatus()
        {
            return await _context.StatusPedidos.ToListAsync();
        }
    }
}
