namespace ApiPedidos.Dtos.Response
{
    public class ResultadoPaginado<T>
    {
        public required IEnumerable<T> Dados { get; set; }
        public int PaginaAtual { get; set; }
        public int TamanhoDaPagina { get; set; }
        public int TotalDeRegistros { get; set; }
        public int TotalDePaginas => (int)Math.Ceiling(TotalDeRegistros / (double)TamanhoDaPagina);
        public bool TemProximaPagina => PaginaAtual < TotalDePaginas;
        public bool TemPaginaAnterior => PaginaAtual > 1;
    }
}
