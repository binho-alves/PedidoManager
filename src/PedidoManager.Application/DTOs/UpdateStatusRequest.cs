using PedidoManager.Domain.Enums;

namespace PedidoManager.Application.DTOs;

public record UpdateStatusRequest(StatusPedido NovoStatus);