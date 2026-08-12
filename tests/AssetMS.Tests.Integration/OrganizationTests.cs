using System.Net;
using System.Net.Http.Json;
using AssetMS.Tests.Integration.Infrastructure;
using FluentAssertions;

namespace AssetMS.Tests.Integration;

public class OrganizationTests : IClassFixture<TestWebAppFactory>
{
    private readonly HttpClient _client;

    public OrganizationTests(TestWebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task AuthenticateAsync()
    {
        var token = await _client.LoginAsync();
        _client.SetBearerToken(token);
    }

    [Fact]
    public async Task GetTree_WithAuth_ReturnsHierarchy()
    {
        await AuthenticateAsync();
        var response = await _client.GetAsync("/api/organization-units/tree");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<List<OrgUnitResponse>>();
        body.Should().NotBeNull();
        body!.Count.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetTree_WithoutAuth_Returns401()
    {
        var response = await _client.GetAsync("/api/organization-units/tree");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateOrgUnit_AsAdmin_Returns201()
    {
        await AuthenticateAsync();

        var response = await _client.PostAsJsonAsync("/api/organization-units", new
        {
            name = "Finance",
            code = "FIN-TEST",
            description = "Finance department"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<OrgUnitResponse>();
        body!.Name.Should().Be("Finance");
        body.Code.Should().Be("FIN-TEST");
    }

    [Fact]
    public async Task CreateOrgUnit_WithDuplicateCode_Returns409()
    {
        await AuthenticateAsync();

        // Create first
        await _client.PostAsJsonAsync("/api/organization-units", new
        {
            name = "Duplicate Test",
            code = "DUP-CODE-1"
        });

        // Try to create same code again
        var response = await _client.PostAsJsonAsync("/api/organization-units", new
        {
            name = "Another Unit",
            code = "DUP-CODE-1"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task GetOrgUnit_WithValidId_ReturnsUnit()
    {
        await AuthenticateAsync();

        var createResp = await _client.PostAsJsonAsync("/api/organization-units", new
        {
            name = "Test Unit",
            code = "TU-GET-01"
        });
        var created = await createResp.Content.ReadFromJsonAsync<OrgUnitResponse>();

        var response = await _client.GetAsync($"/api/organization-units/{created!.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetOrgUnit_WithInvalidId_Returns404()
    {
        await AuthenticateAsync();
        var response = await _client.GetAsync($"/api/organization-units/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task MoveUnit_ToDescendant_Returns422()
    {
        await AuthenticateAsync();

        // Create parent
        var parentResp = await _client.PostAsJsonAsync("/api/organization-units", new
        {
            name = "Move Parent",
            code = "MOV-PAR-01"
        });
        var parent = await parentResp.Content.ReadFromJsonAsync<OrgUnitResponse>();

        // Create child
        var childResp = await _client.PostAsJsonAsync("/api/organization-units", new
        {
            name = "Move Child",
            code = "MOV-CHILD-01",
            parentId = parent!.Id
        });
        var child = await childResp.Content.ReadFromJsonAsync<OrgUnitResponse>();

        // Try to move parent under child (circular)
        var moveResp = await _client.PatchAsJsonAsync(
            $"/api/organization-units/{parent.Id}/move",
            new { newParentId = child!.Id });

        moveResp.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    private record OrgUnitResponse(string Id, string Name, string Code, bool IsActive);
}
