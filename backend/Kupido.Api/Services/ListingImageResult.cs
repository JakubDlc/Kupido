using Kupido.Api.Dtos;

namespace Kupido.Api.Services;

public enum ListingImageUploadStatus
{
    Success,
    NotFound,
    Forbidden,
    TooLarge,
    InvalidType,
    TooManyImages
}

public sealed record ListingImageUploadResult(
    ListingImageUploadStatus Status,
    ListingDto? Listing,
    string? Detail = null);

public enum ListingImageDeleteStatus
{
    Success,
    NotFound,
    Forbidden,
    ImageNotFound
}

public sealed record ListingImageDeleteResult(ListingImageDeleteStatus Status);
