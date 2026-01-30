namespace PedidoManager.Application.DTOs;

public record PedidoRequest(
    int PedidoId,
    int ClienteId,
    List<PedidoItemRequest> Itens);

public record PedidoItemRequest(
    int ProdutoId,
    int Quantidade,
    decimal Valor);