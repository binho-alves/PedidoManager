using PedidoManager.Domain.Interfaces;

namespace PedidoManager.Domain.Services;

public class ImpostoReformaStrategy : ICalculoImpostoStrategy
{
    public decimal Calcular(decimal valorTotal) => valorTotal * 0.2m;
}