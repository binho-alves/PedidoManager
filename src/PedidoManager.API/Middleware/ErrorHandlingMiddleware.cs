namespace PedidoManager.API.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro crítico detectado pelo middleware.");
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new { message = "Ocorreu um erro interno no servidor." });
        }
    }
}