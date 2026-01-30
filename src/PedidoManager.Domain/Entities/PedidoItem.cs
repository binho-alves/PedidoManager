namespace PedidoManager.Domain.Entities;

public class PedidoItem
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal Valor { get; set; }
}