using System.ComponentModel.DataAnnotations;

namespace HospitalApi.DTOs;

/// Shared paging parameters (?page=1&pageSize=10). cus it is validated by
/// [ApiController], a bad value automatically returns 400 + ProblemDetails,
/// so we dont have to repeat the checck in every controller 
public class PagingQuery
{
    [Range(1, int.MaxValue, ErrorMessage = "page must be 1 or greater.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "pageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 10;
}