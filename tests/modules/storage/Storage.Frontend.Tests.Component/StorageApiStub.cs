using System.Net;
using Storage.Contracts.Features;
using WireMock;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace Storage.Frontend.Tests.Component;

internal sealed class StorageApiStub(WireMockServer server)
{
    private const string LocationsPath = "/api/storage/locations";
    private const string RelativePathParameter = "relativePath";

    public void StubLocations(IReadOnlyList<StorageLocationResponse> locations) =>
        server.Given(LocationsRequest())
            .AtPriority(2)
            .RespondWith(Response.Create().WithSuccess()
                .WithBodyAsJson(new GetStorageLocationsResponse(locations), indented: false));

    public void StubDirectories(string locationId, string relativePath, IReadOnlyList<StorageDirectoryResponse> directories) =>
        server.Given(DirectoriesRequest(locationId, relativePath))
            .AtPriority(2)
            .RespondWith(Response.Create().WithSuccess()
                .WithBodyAsJson(new GetDirectoriesResponse(directories), indented: false));

    public Guid FailLocations(HttpStatusCode statusCode) => AddFailure(LocationsRequest(), statusCode);

    public Guid FailDirectories(string locationId, string relativePath, HttpStatusCode statusCode) =>
        AddFailure(DirectoriesRequest(locationId, relativePath), statusCode);

    public void RemoveFailure(Guid mappingId) => server.DeleteMapping(mappingId);

    public int LocationRequests => server.FindLogEntries(LocationsRequest()).Count();

    public string[] DirectoryRequests(string locationId) =>
        server.FindLogEntries(Request.Create().WithPath(DirectoriesPath(locationId)).UsingGet())
            .Select(entry => entry.RequestMessage)
            .OfType<IRequestMessage>()
            .OrderBy(request => request.DateTime)
            .Select(request => request.GetParameter(RelativePathParameter)?.SingleOrDefault() ?? "")
            .ToArray();

    private Guid AddFailure(IRequestBuilder request, HttpStatusCode statusCode)
    {
        var failure = server.Given(request).AtPriority(1);
        failure.RespondWith(Response.Create().WithStatusCode(statusCode));
        return failure.Guid;
    }

    private static IRequestBuilder LocationsRequest() => Request.Create().WithPath(LocationsPath).UsingGet();

    private static string DirectoriesPath(string locationId) => $"{LocationsPath}/{locationId}/directories";

    private static IRequestBuilder DirectoriesRequest(string locationId, string relativePath) =>
        Request.Create().WithPath(DirectoriesPath(locationId)).UsingGet()
            .WithParam(query => query.TryGetValue(RelativePathParameter, out var values)
                ? values.SequenceEqual([relativePath])
                : relativePath.Length == 0);
}
