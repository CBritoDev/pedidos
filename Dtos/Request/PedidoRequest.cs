using System.ComponentModel.DataAnnotations;

namespace ApiPedidos.Dtos.Request
{
    public class PedidoRequest
    {
        [Required]
        [StringLength(100,MinimumLength =(3))]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        [Range(1,10000)]
        public decimal Valor { get; set; }
    }
}
