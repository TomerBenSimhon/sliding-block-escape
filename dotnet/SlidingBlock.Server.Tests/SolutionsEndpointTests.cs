using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using SlidingBlock.Server.Solutions;

namespace SlidingBlock.Server.Tests;

public sealed class SolutionsEndpointTests
{
    // Level 01 is solved by "block 1 by -1, then block 0 by +4".
    private const string SolutionMoves = "{\"blockId\":1,\"distance\":-1},{\"blockId\":0,\"distance\":4}";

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
    public async Task Post_CorrectSolution_Returns200WithMoveCount()
    {
        HttpResponseMessage response = await PostSolution("level-01", "{\"moves\":[" + SolutionMoves + "]}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        SolutionResponse? solution = await response.Content.ReadFromJsonAsync<SolutionResponse>();

        Assert.That(solution, Is.Not.Null);
        Assert.That(solution!.Valid, Is.True);
        Assert.That(solution.MoveCount, Is.EqualTo(2));
        Assert.That(solution.Par, Is.EqualTo(2));
    }

    [Test]
    public async Task Post_BlockedMove_Returns422IllegalMove()
    {
        HttpResponseMessage response = await PostSolution("level-01", "{\"moves\":[{\"blockId\":0,\"distance\":4}]}");

        ApiError error = await ReadError(response, HttpStatusCode.UnprocessableEntity);

        Assert.That(error.Code, Is.EqualTo(ErrorCodes.IllegalMove));
        Assert.That(error.MoveIndex, Is.EqualTo(0));
    }

    [Test]
    public async Task Post_StopsBeforeExit_Returns422NotSolved()
    {
        HttpResponseMessage response = await PostSolution("level-01", "{\"moves\":[{\"blockId\":1,\"distance\":-1}]}");

        ApiError error = await ReadError(response, HttpStatusCode.UnprocessableEntity);

        Assert.That(error.Code, Is.EqualTo(ErrorCodes.NotSolved));
        Assert.That(error.MoveIndex, Is.Null);
    }

    [Test]
    public async Task Post_MoveAfterExit_Returns422MovesAfterSolved()
    {
        string json = "{\"moves\":[" + SolutionMoves + ",{\"blockId\":1,\"distance\":1}]}";

        HttpResponseMessage response = await PostSolution("level-01", json);

        ApiError error = await ReadError(response, HttpStatusCode.UnprocessableEntity);

        Assert.That(error.Code, Is.EqualTo(ErrorCodes.MovesAfterSolved));
        Assert.That(error.MoveIndex, Is.EqualTo(2));
    }

    [Test]
    public async Task Post_UnknownLevel_Returns404()
    {
        HttpResponseMessage response = await PostSolution("nope", "{\"moves\":[]}");

        ApiError error = await ReadError(response, HttpStatusCode.NotFound);

        Assert.That(error.Code, Is.EqualTo(ErrorCodes.LevelNotFound));
    }

    [TestCase("{\"moves\":null}", TestName = "Post_MovesNull_Returns400InvalidRequest")]
    [TestCase("{\"moves\":[{\"blockId\":1,\"distance\":0}]}", TestName = "Post_DistanceZero_Returns400InvalidRequest")]
    [TestCase("{\"moves\":[{\"blockId\":1}]}", TestName = "Post_DistanceMissing_Returns400InvalidRequest")]
    [TestCase("{\"moves\":[{\"blockId\":1,\"distance\":-1},null]}", TestName = "Post_NullMove_Returns400InvalidRequest")]
    public async Task Post_BrokenRequest_Returns400InvalidRequest(string json)
    {
        HttpResponseMessage response = await PostSolution("level-01", json);

        ApiError error = await ReadError(response, HttpStatusCode.BadRequest);

        Assert.That(error.Code, Is.EqualTo(ErrorCodes.InvalidRequest));
    }

    [Test]
    public async Task Post_TooManyMoves_Returns400()
    {
        HttpResponseMessage response = await PostSolution("level-01", RepeatedMoves(SolutionValidator.MaxMoves + 1));

        ApiError error = await ReadError(response, HttpStatusCode.BadRequest);

        Assert.That(error.Code, Is.EqualTo(ErrorCodes.InvalidRequest));
    }

    [Test]
    public async Task Post_ExactlyMaxMoves_PassesValidation()
    {
        // Not a 400: the validator lets MaxMoves through. Then Replay stops at the 2nd move,
        // because block 1 can't go down twice.
        HttpResponseMessage response = await PostSolution("level-01", RepeatedMoves(SolutionValidator.MaxMoves));

        ApiError error = await ReadError(response, HttpStatusCode.UnprocessableEntity);

        Assert.That(error.Code, Is.EqualTo(ErrorCodes.IllegalMove));
        Assert.That(error.MoveIndex, Is.EqualTo(1));
    }

    private Task<HttpResponseMessage> PostSolution(string levelId, string json)
    {
        StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
        return _client.PostAsync($"/v1/levels/{levelId}/solutions", content);
    }

    // Checks the status, then reads the body as an ApiError (never null when it returns).
    private static async Task<ApiError> ReadError(HttpResponseMessage response, HttpStatusCode expectedStatus)
    {
        Assert.That(response.StatusCode, Is.EqualTo(expectedStatus));

        ApiError? error = await response.Content.ReadFromJsonAsync<ApiError>();

        Assert.That(error, Is.Not.Null);
        return error!;
    }

    private static string RepeatedMoves(int count)
    {
        IEnumerable<string> moves = Enumerable.Repeat("{\"blockId\":1,\"distance\":-1}", count);
        return "{\"moves\":[" + string.Join(",", moves) + "]}";
    }
}
