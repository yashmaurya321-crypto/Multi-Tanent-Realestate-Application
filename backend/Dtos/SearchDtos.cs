namespace backend.Dtos;

public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);

public record PropertyFilter(string? Q, string? City, string? Category, string? ListingType,
    string? Status, decimal? MinPrice, decimal? MaxPrice, short? Bedrooms,
    string? Amenity, string? Sort, int Page = 1, int PageSize = 12);
