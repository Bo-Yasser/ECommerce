namespace ECommerce.UseCases.Common.Models;

public sealed record UserFilter(
    string? Search = null,
    string? Role = null,
    bool? IsLockedOut = null,
    DateTimeOffset? CreatedFrom = null,
    DateTimeOffset? CreatedTo = null);
