namespace PedidoManager.Domain.Interfaces;

public interface ICalculoImpostoStrategy
{
    decimal Calcular(decimal valorTotal);
}