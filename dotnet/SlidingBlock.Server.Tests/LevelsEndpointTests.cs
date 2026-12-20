using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;

namespace SlidingBlock.Server.Tests;

public sealed class LevelsEndpointTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [OneTimeSetUp]
    public void StartServer()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [OneTimeTearDown]
    public void StopServer()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task Health_ReturnsOk()
    {
        HttpResponseMessage response = await _client.GetAsync("/health");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task GetLevel_KnownId_ReturnsParAndSolverMoves()
    {
        HttpResponseMessage response = await _client.GetAsync("/v1/levels/level-03");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        LevelResponse? levelResponse = await response.Content.ReadFromJsonAsync<LevelResponse>();

        Assert.That(levelResponse, Is.Not.Null);
        Assert.That(levelResponse!.Id, Is.EqualTo("level-03"));
        Assert.That(levelResponse.Par, Is.EqualTo(3));
        Assert.That(levelResponse.SolverMoves, Is.EqualTo(3));
    }

    [Test]
    public async Task GetLevel_HardestLevel_ParMatchesSolver()
    {
        HttpResponseMessage response = await _client.GetAsync("/v1/levels/level-10");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        LevelResponse? levelResponse = await response.Content.ReadFromJsonAsync<LevelResponse>();

        Assert.That(levelResponse, Is.Not.Null);
        Assert.That(levelResponse!.Par, Is.EqualTo(10));
        Assert.That(levelResponse.SolverMoves, Is.EqualTo(10));
    }

    [Test]
    public async Task GetLevel_UnknownId_Returns404WithCode()
    {
        HttpResponseMessage response = await _client.GetAsync("/v1/levels/nope");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

        ApiError? error = await response.Content.ReadFromJsonAsync<ApiError>();

        Assert.That(error, Is.Not.Null);
        Assert.That(error!.Code, Is.EqualTo(ErrorCodes.LevelNotFound));
    }
}
