using System.Text.Json.Serialization;
using BasicApi.Models;

namespace BasicApi.Json;

/// <summary>Source-generated JSON metadata for the portal contract types.</summary>
[JsonSerializable(typeof(Contribution))]
[JsonSerializable(typeof(List<Contribution>))]
[JsonSerializable(typeof(Review))]
[JsonSerializable(typeof(List<Review>))]
[JsonSerializable(typeof(ReviewPeriod))]
[JsonSerializable(typeof(List<ReviewPeriod>))]
[JsonSerializable(typeof(ContributionRequest))]
[JsonSerializable(typeof(ReviewRequest))]
[JsonSerializable(typeof(LoginRequest))]
[JsonSerializable(typeof(LoginResponse))]
[JsonSerializable(typeof(MeResponse))]
[JsonSerializable(typeof(AppInfo))]
[JsonSerializable(typeof(LifetimeResponse))]
internal sealed partial class PortalJsonContext : JsonSerializerContext
{
}
