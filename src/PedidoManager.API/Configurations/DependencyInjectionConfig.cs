using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PedidoManager.Application.Services;
using PedidoManager.Application.Validations;
using PedidoManager.Data.Context;
using PedidoManager.Data.Repositories;
using PedidoManager.Domain.Interfaces;
using PedidoManager.Domain.Services;

namespace PedidoManager.API.Configurations;

public static class DependencyInjectionConfig
{
    // 1. Configuração específica de Banco de Dados 
    public static IServiceCollection AddDatabaseConfig(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("GestaoPedidosDb"));

        return services;
    }

    // 2. Registro de Repositórios e Serviços de Aplicação
    public static IServiceCollection AddDependencyInjection(this IServiceCollection services)
    {
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<PedidoService>();

        return services;
    }

    // 3. Lógica de Feature Flag para Estratégias de Imposto
    public static IServiceCollection AddTaxStrategyConfig(this IServiceCollection services, IConfiguration configuration)
    {
         var usarReforma = configuration.GetValue<bool>("FeatureManagement:UsarReformaTributaria");

        if (usarReforma)
        {
             services.AddScoped<ICalculoImpostoStrategy, ImpostoReformaStrategy>();
        }
        else
        {
             services.AddScoped<ICalculoImpostoStrategy, ImpostoVigenteStrategy>();
        }

        return services;
    }

    // 4. Configuração de Validação Automática (FluentValidation)
    public static IServiceCollection AddValidationConfig(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<PedidoRequestValidator>();

        return services;
    }
}