using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Models;

public sealed class PagedRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    // Validation is supplemented by server-side clamping in the controller.
    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}
