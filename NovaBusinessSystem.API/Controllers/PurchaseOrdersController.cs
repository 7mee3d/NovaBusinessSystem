
using Microsoft.AspNetCore.Mvc;
using NovaBusinessSystem.BL.Interfaces;
using NovaBusinessSystem.DTOs.Suppliers.PurchaseOrdersManagment;

[ApiController]
[Route("/api/PurchaseOrders")]
public class PurchaseOrdersController : ControllerBase
{

    private readonly IPurchaseOrdersService _service;

    public PurchaseOrdersController(IPurchaseOrdersService service)
    {
        _service = service ?? throw new Exception(nameof(service));
    }

    [HttpGet]
    public async Task<ActionResult<ListPurchaseOrdersResultDto>> ListPurchaseOrdersAsync(
        [FromQuery] ListPurchaseOrdersRequestDto purchaseOrdersRequest)
    {
        var purchaseOrders = await _service.listPurchaseOrdersAsync(purchaseOrdersRequest);

        return Ok(purchaseOrders);
    }
}