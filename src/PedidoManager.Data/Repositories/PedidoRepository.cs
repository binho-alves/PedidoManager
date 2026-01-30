using Microsoft.EntityFrameworkCore;
using PedidoManager.Data.Context;
using PedidoManager.Domain.Entities;
using PedidoManager.Domain.Enums;
using PedidoManager.Domain.Interfaces;

namespace PedidoManager.Data.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _context;

    public PedidoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistePedido(int pedidoId)
    {
        return await _context.Pedidos.AnyAsync(p => p.PedidoId == pedidoId);
    }

    public async Task Adicionar(Pedido pedido)
    {
        await _context.Pedidos.AddAsync(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task<Pedido?> ObterPorId(int pedidoId)
    {
        return await _context.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
    }

    public async Task<IEnumerable<Pedido>> ObterPorStatus(StatusPedido status)
    {
        return await _context.Pedidos
            .AsNoTracking()
            .Where(p => p.Status == status)
            .Include(p => p.Itens)
            .ToListAsync();
    }

    public async Task Atualizar(Pedido pedido)
    {
        _context.Pedidos.Update(pedido);
        await _context.SaveChangesAsync();
    }
}