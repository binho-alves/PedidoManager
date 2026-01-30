using Bogus;
using FluentAssertions;
using NSubstitute;
using PedidoManager.Application.DTOs;
using PedidoManager.Application.Services;
using PedidoManager.Domain.Entities;
using PedidoManager.Domain.Enums;
using PedidoManager.Domain.Interfaces;
using Xunit;

namespace PedidoManager.Tests.Unit.Services;

public class PedidoServiceTests
{
    private readonly IPedidoRepository _repository;
    private readonly ICalculoImpostoStrategy _taxStrategy;
    private readonly PedidoService _pedidoService;
    private readonly Faker _faker;

    public PedidoServiceTests()
    {
        _repository = Substitute.For<IPedidoRepository>();
        _taxStrategy = Substitute.For<ICalculoImpostoStrategy>();

        _pedidoService = new PedidoService(_repository, _taxStrategy);

        _faker = new Faker("pt_BR");
    }

    [Fact]
    public async Task ProcessarNovoPedido_DeveRetornarSucesso_QuandoPedidoEhValido()
    {
        // Arrange
        var request = CriarPedidoRequestFalso();
        _repository.ExistePedido(request.PedidoId).Returns(false);
        _taxStrategy.Calcular(Arg.Any<decimal>()).Returns(10m);

        // Act
        var result = await _pedidoService.ProcessarNovoPedido(request);

        // Assert
        result.Success.Should().BeTrue();
        result.Pedido.Should().NotBeNull();
        await _repository.Received(1).Adicionar(Arg.Any<Pedido>());
    }

    [Fact]
    public async Task ProcessarNovoPedido_DeveRetornarErro_QuandoPedidoJaExiste()
    {
        // Arrange
        var request = CriarPedidoRequestFalso();
        _repository.ExistePedido(request.PedidoId).Returns(true);

        // Act
        var result = await _pedidoService.ProcessarNovoPedido(request);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Be("Pedido já cadastrado.");
        await _repository.DidNotReceive().Adicionar(Arg.Any<Pedido>());
    }

    [Theory]    
    [InlineData(100, 30)] // 30%   
    [InlineData(100, 20)] // 20%
    public async Task ProcessarNovoPedido_DeveCalcularImpostoCorretamente(decimal valorTotal, decimal impostoEsperado)
    {
        // Arrange
        var request = new PedidoRequest(1, 1, new List<PedidoItemRequest>
        {
            new(101, 1, valorTotal)
        });

        _repository.ExistePedido(Arg.Any<int>()).Returns(false);
        _taxStrategy.Calcular(valorTotal).Returns(impostoEsperado);

        // Act
        var result = await _pedidoService.ProcessarNovoPedido(request);

        // Assert
        result.Pedido!.Imposto.Should().Be(impostoEsperado);
    }

    private PedidoRequest CriarPedidoRequestFalso()
    {
        return new PedidoRequest(
            _faker.Random.Int(1, 10000),
            _faker.Random.Int(1, 1000),
            new List<PedidoItemRequest> { new(101, 2, 50.0m) }
        );
    }

    [Fact]
    public async Task AtualizarStatus_DeveRetornarTrue_QuandoPedidoExiste()
    {
        // Arrange
        var pedidoId = _faker.Random.Int(1, 1000);
        var novoStatus = StatusPedido.Processado;
        var pedidoExistente = new Pedido { PedidoId = pedidoId, Status = StatusPedido.Criado };

        _repository.ObterPorId(pedidoId).Returns(pedidoExistente);

        // Act
        var result = await _pedidoService.AtualizarStatus(pedidoId, novoStatus);

        // Assert
        result.Should().BeTrue();
        pedidoExistente.Status.Should().Be(novoStatus);
        await _repository.Received(1).Atualizar(Arg.Any<Pedido>());
    }

    [Fact]
    public async Task AtualizarStatus_DeveRetornarFalse_QuandoPedidoNaoExiste()
    {
        // Arrange
        var pedidoId = 999;
        _repository.ObterPorId(pedidoId).Returns((Pedido)null!);

        // Act
        var result = await _pedidoService.AtualizarStatus(pedidoId, StatusPedido.Processado);

        // Assert
        result.Should().BeFalse();
        await _repository.DidNotReceive().Atualizar(Arg.Any<Pedido>());
    }
}