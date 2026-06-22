using System.Text.Json;

namespace ApiPedidos.Middlewares
{
    public class ErrorHandlingMiddleware(RequestDelegate _next, ILogger<ErrorHandlingMiddleware> _logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro grave no sistema. Mensagem original: {MensagemDeErro}", ex.Message);

                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                var erro = new
                {
                    Mensagem = "Ops! Ocorreu um erro interno no servidor. Tente novamente em instantes! :)"
                };

                var json = JsonSerializer.Serialize(erro);

                await context.Response.WriteAsync(json);
            }
        }
    }
}
