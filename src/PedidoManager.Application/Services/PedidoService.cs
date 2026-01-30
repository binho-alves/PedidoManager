using PedidoManager.Application.DTOs;
using PedidoManager.Domain.Entities;
using PedidoManager.Domain.Enums;
using PedidoManager.Domain.Interfaces;

namespace PedidoManager.Application.Services;

public class PedidoService
{
    private readonly IPedidoRepository _repository;
    private readonly ICalculoImpostoStrategy _impostoStrategy;

    public PedidoService(IPedidoRepository repository, ICalculoImpostoStrategy impostoStrategy)
    {
        _repository = repository;
        _impostoStrategy = impostoStrategy;
    }

    public async Task<(bool Success, string Message, PedidoResponse? Pedido)> ProcessarNovoPedido(PedidoRequest request)
    {
        if (await _repository.ExistePedido(request.PedidoId))
        {
            return (false, "Pedido já cadastrado.", null);
        }

        var novoPedido = new Pedido
        {
            PedidoId = request.PedidoId,
            ClienteId = request.ClienteId,
            Itens = request.Itens.Select(i => new PedidoItem
            {
                ProdutoId = i.ProdutoId,
                Quantidade = i.Quantidade,
                Valor = i.Valor
            }).ToList()
        };

        novoPedido.CalcularImposto(_impostoStrategy);

        await _repository.Adicionar(novoPedido);

        var response = new PedidoResponse(
            novoPedido.Id,
            novoPedido.PedidoId,
            novoPedido.Imposto,
            novoPedido.Status);

        return (true, "Sucesso", response);
    }

    public async Task<PedidoResponse?> ObterPorId(int pedidoId)
    {
        var p = await _repository.ObterPorId(pedidoId);
        if (p == null) return null;

        return new PedidoResponse(p.Id, p.PedidoId, p.Imposto, p.Status);
    }

    public async Task<IEnumerable<PedidoResponse>> ListarPorStatus(StatusPedido status)
    {
        var pedidos = await _repository.ObterPorStatus(status);
        return pedidos.Select(p => new PedidoResponse(p.Id, p.PedidoId, p.Imposto, p.Status));
    }

    public async Task<bool> AtualizarStatus(int pedidoId, StatusPedido novoStatus)
    {
        var pedido = await _repository.ObterPorId(pedidoId);
        if (pedido == null) return false;

        pedido.Status = novoStatus;
        await _repository.Atualizar(pedido);
        return true;
    }
}