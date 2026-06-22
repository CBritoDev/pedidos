namespace ApiPedidos.Entities
{
    public class Pedido
    {
        public Guid Id { get; set; }
        public string ClienteId { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }
}
