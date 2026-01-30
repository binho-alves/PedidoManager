using PedidoManager.Domain.Entities;
using PedidoManager.Domain.Enums;

namespace PedidoManager.Domain.Interfaces;

public interface IPedidoRepository
{
    Task<bool> ExistePedido(int pedidoId);
    Task Adicionar(Pedido pedido);
    Task<Pedido?> ObterPorId(int pedidoId); 
    Task<IEnumerable<Pedido>> ObterPorStatus(StatusPedido status);
    Task Atualizar(Pedido pedido);
}