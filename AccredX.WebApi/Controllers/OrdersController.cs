// Legacy endpoint — kept for backward compatibility with the MAUI WebApiViewModel.
// Will be replaced by AccredApplication endpoints in a future sprint.
using AccredX.WebApi.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccredX.WebApi.Controllers;

/// <summary>Legacy orders endpoint (retained for backward-compatibility).</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    // The Orders data has been migrated to AccredApplications.
    // This stub keeps existing MAUI ViewModel bindings from returning 404.

    /// <summary>Returns an empty list (orders migrated to Applications).</summary>
    [HttpGet]
    public IActionResult GetOrders() =>
        Ok(ApiResponse<IEnumerable<object>>.Ok(Array.Empty<object>()));

    /// <summary>Returns 410 Gone — use /api/applications instead.</summary>
    [HttpGet("{id:int}")]
    public IActionResult GetOrder(int id) =>
        StatusCode(410, ApiResponse.Fail("GONE", "Orders have been migrated. Use /api/applications instead."));
}
