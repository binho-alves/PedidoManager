using Microsoft.AspNetCore.Mvc;
using PedidoManager.Application.DTOs;
using PedidoManager.Application.Services;
using PedidoManager.Domain.Enums;

namespace PedidoManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService _pedidoService;
    private readonly ILogger<PedidosController> _logger;

    public PedidosController(PedidoService pedidoService, ILogger<PedidosController> logger)
    {
        _pedidoService = pedidoService;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post([FromBody] PedidoRequest request)
    {
        _logger.LogInformation("Recebendo novo pedido: {PedidoId}", request.PedidoId);

        var (success, message, response) = await _pedidoService.ProcessarNovoPedido(request);

        if (!success)
        {
            _logger.LogWarning("Falha ao processar pedido {PedidoId}: {Message}", request.PedidoId, message);
            return BadRequest(new { message });
        }

        return CreatedAtAction(nameof(GetById), new { id = response!.PedidoId }, response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var pedido = await _pedidoService.ObterPorId(id);

        if (pedido == null)
        {
            return NotFound(new { message = $"Pedido {id} não encontrado." });
        }

        return Ok(pedido);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetByStatus([FromQuery] StatusPedido status)
    {
        _logger.LogInformation("Consultando pedidos com status: {Status}", status);

        var pedidos = await _pedidoService.ListarPorStatus(status);

        return Ok(pedidos);
    }

    [HttpPatch("{id}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        _logger.LogInformation("Solicitando alteração de status do pedido {Id} para {Status}", id, request.NovoStatus);

        var atualizado = await _pedidoService.AtualizarStatus(id, request.NovoStatus);

        return atualizado ? NoContent() : NotFound();
    }
}