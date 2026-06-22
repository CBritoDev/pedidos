using ApiPedidos.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiPedidos.Contracts;
using System.Security.Claims;
using ApiPedidos.Dtos.Request;
using ApiPedidos.Dtos.Response;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace ApiPedidos.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class PedidosController(
        IPedidoRepository pedidoRepository, 
        IDistributedCache cache,
        IStatusRepository statusRepository) : Controller
    {
        [HttpPost]
        public async Task<IActionResult> CriarPedido([FromBody] PedidoRequest request)
        {
            var clienteId =  User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (clienteId == null)
                return Unauthorized("Token inválido.");

            var novoPedido = new Pedido
            {
                ClienteId = clienteId,
                DataCriacao = DateTime.Now,
                Id = Guid.NewGuid(),
                Descricao = request.Descricao,
                Valor = request.Valor
            };

            novoPedido = await pedidoRepository.CriarPedido(novoPedido);

            return StatusCode(201, new { Mensagem = "Pedido criado com sucesso", Pedido = novoPedido});
        }


        [HttpDelete("{pedidoId}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> DeletarPedido(Guid pedidoId)
        {
            var pedido = await pedidoRepository.GetPedidoAsync(pedidoId);
            if (pedido == null)
                return NotFound(new { Mensagem = "Pedido não encontrado para o ID fornecido" });

            await pedidoRepository.DeletarPedido(pedido);
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetPedidosCliente(
            [FromQuery] int numeroDaPagina, 
            [FromQuery] int tamanhoDaPagina,
            [FromQuery] decimal? valorMinimo,
            [FromQuery] string? ordenarPor)
        {
            var clienteId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (clienteId == null)
                return Unauthorized("Token inválido.");


            (var pedidos,var qtdePedidos) = await pedidoRepository.GetPedidosPorClienteAsync(clienteId, numeroDaPagina, tamanhoDaPagina, valorMinimo, ordenarPor);

            var pagina = new ResultadoPaginado<Pedido>
            {
                Dados = pedidos,
                PaginaAtual = numeroDaPagina,
                TamanhoDaPagina = tamanhoDaPagina,
                TotalDeRegistros = qtdePedidos
            };

            return Ok(pagina);
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetStatusDisponiveis()
        {
            var chaveCache = $"Status_Pedidos";
            var statusJson = await cache.GetStringAsync(chaveCache);
            
            if (!string.IsNullOrEmpty(statusJson))
            {
                var statusCache = JsonSerializer.Deserialize<IEnumerable<StatusPedido>>(statusJson);
                return Ok(statusCache);
            }

            var statusBanco = await statusRepository.ListarStatus();
            var opcoesCache = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
            };

            var dadosJson = JsonSerializer.Serialize(statusBanco);
            await cache.SetStringAsync(chaveCache, dadosJson, opcoesCache);

            return Ok(statusBanco);
        }
        
        [HttpPost("status")]
        public async Task<IActionResult> AdicionarNovoStatus([FromBody] string novoStatus)
        {
            var status = new StatusPedido { Status = novoStatus };
            
            await statusRepository.AdicionarStatus(status);
            
            await cache.RemoveAsync("Status_Pedidos");

            return Ok(new { Mensagem = "Status adicionado e inserido na memória do cache!", Status=status.Id});
        }

        [HttpGet("{pedidoId}")]
        public async Task<IActionResult> GetPedido(Guid pedidoId)
        {
            var pedido = await pedidoRepository.GetPedidoAsync(pedidoId);
            if (pedido == null)
                return NotFound(new { Mensagem = "Pedido não encontrado para o ID fornecido" });

            return Ok(pedido);
        }

    }
}
