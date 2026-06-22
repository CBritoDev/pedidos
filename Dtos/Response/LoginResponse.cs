namespace ApiPedidos.Dtos.Response
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty; // O JWT
        public string RefreshToken { get; set; } = string.Empty; // O Renovador
    }
}
