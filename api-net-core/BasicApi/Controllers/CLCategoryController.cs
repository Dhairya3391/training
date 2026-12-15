// Module: CLCategoryController
// Purpose: handles category CRUD requests.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using BasicApi.BAL;
using ApiResponse = BasicApi.Helpers.Response;
using BasicApi.Models;
using BasicApi.Models.DTO;
using BasicApi.Models.POCO;
using BasicApi.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BasicApi.Controllers;

/// <summary>
/// Category CRUD through the CL -> BAL -> DAL layering. Reads allow any signed-in
/// user; writes are restricted to lead roles so the authorization policy is
/// visible in a real endpoint.
/// </summary>
[ApiController]
[Route("api/v1/categories")]
[Authorize]
public sealed class CLCategoryController(BALCategory balCategory) : ControllerBase
{

    /// <summary>GET /api/v1/categories?includeInactive=false</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse>> GetAll(
        [FromQuery] bool includeInactive,
        CancellationToken cancellationToken)
    {
        var result = await balCategory.GetAllAsync(includeInactive, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    /// <summary>GET /api/v1/categories/{id:int:min(1)}</summary>
    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse>> Get(int id, CancellationToken cancellationToken)
    {
        var result = await balCategory.GetAsync(id, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    /// <summary>POST /api/v1/categories — leads only.</summary>
    [HttpPost]
    [Authorize(Policy = Policies.Leads)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse>> Create(CategoryRequest objDto, CancellationToken cancellationToken)
    {
        if (objDto.Id != 0)
        {
            return BadRequest(ApiResponse.Fail("Do not include an id when creating a category."));
        }

        var result = await balCategory.SaveAsync(objDto, cancellationToken);
        return result.StatusCode == StatusCodes.Status201Created
            ? CreatedAtAction(
                nameof(Get),
                new { id = ((Category)result.Response.Data!).Id },
                result.Response)
            : StatusCode(result.StatusCode, result.Response);
    }

    /// <summary>PUT /api/v1/categories/{id:int:min(1)} — leads only.</summary>
    [HttpPut("{id:int:min(1)}")]
    [Authorize(Policy = Policies.Leads)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse>> Update(
        int id,
        CategoryRequest objDto,
        CancellationToken cancellationToken)
    {
        if (objDto.Id != 0 && objDto.Id != id)
        {
            return BadRequest(ApiResponse.Fail("Body id does not match the route id."));
        }

        objDto.Id = id;
        var result = await balCategory.SaveAsync(objDto, cancellationToken);
        return StatusCode(result.StatusCode, result.Response);
    }

    /// <summary>DELETE /api/v1/categories/{id:int:min(1)} — leads only.</summary>
    [HttpDelete("{id:int:min(1)}")]
    [Authorize(Policy = Policies.Leads)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse>> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await balCategory.DeleteAsync(id, cancellationToken);
        return result.StatusCode == StatusCodes.Status204NoContent
            ? NoContent()
            : StatusCode(result.StatusCode, result.Response);
    }
}
