using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using PedidoManager.Application.DTOs;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace PedidoManager.Tests.Integration;

public class PedidosIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public PedidosIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_Pedido_Deve_Retornar_201_E_Salvar_No_Banco()
    {
        // Arrange
        var novoPedido = new PedidoRequest(123, 456, new List<PedidoItemRequest>
        {
            new(1001, 2, 52.70m)
        });

        // Act
        var response = await _client.PostAsJsonAsync("/api/pedidos", novoPedido);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain("/api/Pedidos/123");

        var conteudo = await response.Content.ReadFromJsonAsync<PedidoResponse>(_jsonOptions);

        conteudo.Should().NotBeNull();
        conteudo!.PedidoId.Should().Be(123);

        conteudo.Imposto.Should().BeGreaterThan(0);
        conteudo.Status.ToString().Should().Be("Criado");
    }
}