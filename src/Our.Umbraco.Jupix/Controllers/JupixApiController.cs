using Microsoft.AspNetCore.Mvc;
using Our.Umbraco.Jupix.Models;
using Our.Umbraco.Jupix.Services;
using Umbraco.Cms.Web.Common.Controllers;

namespace Our.Umbraco.Jupix.Controllers;

/// <summary>
/// Public read-only API for querying JUPIX listings.
/// Route: <c>/umbraco/api/jupix/*</c>
/// </summary>
public class JupixApiController : UmbracoApiController
{
    private readonly IJupixService _service;

    public JupixApiController(IJupixService service)
    {
        _service = service;
    }

    /// <summary>
    /// GET /umbraco/api/jupix/properties
    /// </summary>
    [HttpGet]
    public async Task<IEnumerable<PropertyListing>> Properties(CancellationToken cancellationToken)
        => await _service.GetAllAsync(cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// GET /umbraco/api/jupix/property/{id}
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PropertyListing>> Property(string id, CancellationToken cancellationToken)
    {
        var listing = await _service.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return listing is null ? NotFound() : Ok(listing);
    }

    /// <summary>
    /// GET /umbraco/api/jupix/status
    /// </summary>
    [HttpGet]
    public object Status() => new
    {
        lastSyncedAt = _service.LastSyncedAt,
    };
}
