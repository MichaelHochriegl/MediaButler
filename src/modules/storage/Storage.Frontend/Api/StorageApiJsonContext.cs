using System.Text.Json;
using System.Text.Json.Serialization;
using Storage.Contracts.Features;

namespace Storage.Frontend.Api;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(GetStorageLocationsResponse))]
[JsonSerializable(typeof(GetDirectoriesResponse))]
internal partial class StorageApiJsonContext : JsonSerializerContext;