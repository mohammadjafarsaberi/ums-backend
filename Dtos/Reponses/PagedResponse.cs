using System.Text.Json.Serialization;

namespace UMS.Dtos.Reponses;

public record PagedResponse<T>(
    [property: JsonPropertyName("data")] IReadOnlyList<T> Data,
    [property: JsonPropertyName("total")] int Total,
    [property: JsonPropertyName("per_page")] int PerPage,
    [property: JsonPropertyName("current_page")] int CurrentPage,
    [property: JsonPropertyName("last_page")] int LastPage,
    [property: JsonPropertyName("first_page_url")] string FirstPageUrl,
    [property: JsonPropertyName("last_page_url")] string LastPageUrl,
    [property: JsonPropertyName("next_page_url")] string? NextPageUrl,
    [property: JsonPropertyName("prev_page_url")] string? PrevPageUrl,
    [property: JsonPropertyName("path")] string Path,
    [property: JsonPropertyName("from")] long? From,
    [property: JsonPropertyName("to")] long? To);
