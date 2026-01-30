using FluentValidation;
using PedidoManager.Application.DTOs;

namespace PedidoManager.Application.Validations;

public class PedidoRequestValidator : AbstractValidator<PedidoRequest>
{
    public PedidoRequestValidator()
    {
        RuleFor(x => x.PedidoId).GreaterThan(0).WithMessage("O ID do pedido deve ser maior que zero.");
        RuleFor(x => x.ClienteId).GreaterThan(0).WithMessage("O ID do cliente é obrigatório.");
        RuleFor(x => x.Itens).NotEmpty().WithMessage("O pedido deve conter pelo menos um item.");
        RuleForEach(x => x.Itens).ChildRules(item => {
            item.RuleFor(i => i.Quantidade).GreaterThan(0);
            item.RuleFor(i => i.Valor).GreaterThan(0);
        });
    }
}
