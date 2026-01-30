using PedidoManager.Domain.Enums;
using PedidoManager.Domain.Interfaces;

namespace PedidoManager.Domain.Entities;

public class Pedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public int ClienteId { get; set; }
    public decimal Imposto { get; private set; }
    public StatusPedido Status { get; set; } = StatusPedido.Criado;
    public List<PedidoItem> Itens { get; set; } = new();

    public void CalcularImposto(ICalculoImpostoStrategy strategy)
    {
        var valorTotalItens = Itens.Sum(i => i.Quantidade * i.Valor);
        Imposto = strategy.Calcular(valorTotalItens);
    }
}