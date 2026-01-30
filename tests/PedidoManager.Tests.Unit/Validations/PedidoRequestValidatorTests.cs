using FluentValidation.TestHelper;
using PedidoManager.Application.DTOs;
using PedidoManager.Application.Validations;
using Xunit;

namespace PedidoManager.Tests.Unit.Validations;

public class PedidoRequestValidatorTests
{
    private readonly PedidoRequestValidator _validator;

    public PedidoRequestValidatorTests()
    {
        _validator = new PedidoRequestValidator();
    }

    [Fact]
    public void Deve_Ter_Erro_Quando_PedidoId_For_Vazio()
    {
        var request = new PedidoRequest(0, 1, new List<PedidoItemRequest>());
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.PedidoId);
    }

    [Fact]
    public void Deve_Ter_Erro_Quando_Nao_Houver_Itens()
    {
        var request = new PedidoRequest(1, 1, new List<PedidoItemRequest>());
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Itens);
    }

    [Fact]
    public void Nao_Deve_Ter_Erro_Quando_Request_For_Valido()
    {
        var request = new PedidoRequest(1, 1, new List<PedidoItemRequest>
        {
            new(101, 2, 10.5m)
        });
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}