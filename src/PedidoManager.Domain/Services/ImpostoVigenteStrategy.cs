using PedidoManager.Domain.Interfaces;

namespace PedidoManager.Domain.Services;

public class ImpostoVigenteStrategy : ICalculoImpostoStrategy
{
    public decimal Calcular(decimal valorTotal) => valorTotal * 0.3m;
}