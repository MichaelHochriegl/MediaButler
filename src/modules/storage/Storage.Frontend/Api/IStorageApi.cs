using Refit;
using Storage.Contracts.Features;

namespace Storage.Frontend.Api;

public interface IStorageApi
{
    [Get("/api/storage/locations")]
    Task<IApiResponse<GetStorageLocationsResponse>> GetStorageLocationsAsync(CancellationToken cancellationToken = default);

    [Get("/api/storage/locations/{locationId}/directories")]
    Task<IApiResponse<GetDirectoriesResponse>> GetDirectoriesAsync(
        string locationId,
        [AliasAs("relativePath")] string? relativePath = null,
        CancellationToken cancellationToken = default);
}
