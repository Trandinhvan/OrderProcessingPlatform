using InventoryService.Application;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Api.Controllers;

[ApiController]
[Route("api/inventory")]
public sealed class InventoryController : ControllerBase
{
    private readonly InventoryUseCases _useCases;

    public InventoryController(InventoryUseCases useCases)
    {
        _useCases = useCases;
    }

    [HttpPost]
    [ProducesResponseType(typeof(InventoryResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InventoryResponse>> Create(
        [FromBody] CreateInventoryRequest request,
        CancellationToken cancellationToken)
    {
        var item = await _useCases.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { productId = item.ProductId }, item);
    }

    [HttpPost("reserve")]
    [ProducesResponseType(typeof(InventoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InventoryResponse>> Reserve(
        [FromBody] ReserveInventoryRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _useCases.ReserveAsync(request, cancellationToken));
    }

    [HttpPost("release")]
    [ProducesResponseType(typeof(InventoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InventoryResponse>> Release(
        [FromBody] ReleaseInventoryRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _useCases.ReleaseAsync(request, cancellationToken));
    }

    [HttpGet("{productId:guid}")]
    [ProducesResponseType(typeof(InventoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InventoryResponse>> Get(
        Guid productId,
        CancellationToken cancellationToken)
    {
        return Ok(await _useCases.GetAsync(productId, cancellationToken));
    }

    [HttpPut("{productId:guid}/stock")]
    [ProducesResponseType(typeof(InventoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InventoryResponse>> UpdateStock(
        Guid productId,
        [FromBody] UpdateStockRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _useCases.UpdateStockAsync(productId, request, cancellationToken));
    }
}
