using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace UMS.Dtos;

public record QueryRequest
{
    [FromQuery(Name = "page"), Range(1, int.MaxValue)]
    public int PageNumber { get; init; } = 1;

    [FromQuery(Name = "page_size"), Range(1, 100)]
    public int PageSize { get; init; } = 20;

    [FromQuery(Name = "sort")]
    public string? SortBy { get; init; }

    [FromQuery(Name = "search")]
    public string? Search { get; init; }
}
