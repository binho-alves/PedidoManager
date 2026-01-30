using PedidoManager.Domain.Enums;

namespace PedidoManager.Application.DTOs;

public record PedidoResponse(
    int Id,
    int PedidoId,
    decimal Imposto,
    StatusPedido Status);