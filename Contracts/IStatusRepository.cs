using ApiPedidos.Entities;

namespace ApiPedidos.Contracts
{
    public interface IStatusRepository
    {
        Task<StatusPedido> AdicionarStatus(StatusPedido status);
        Task<IEnumerable<StatusPedido>> ListarStatus();
    }
}
