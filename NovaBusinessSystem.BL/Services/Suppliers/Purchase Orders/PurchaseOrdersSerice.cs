using NovaBusinessSystem.BL.Interfaces;
using NovaBusinessSystem.DTOs.Suppliers.PurchaseOrdersManagment;

namespace NovaBusinessSystem.BL.Services;

public class PurchaseOrdersService : IPurchaseOrdersService
{

    private readonly IPurchaseOrdersRepository _repository;

    public PurchaseOrdersService(IPurchaseOrdersRepository repository)
    {
        _repository = repository ?? throw new Exception(nameof(repository));
    }

    public Task<ListPurchaseOrdersResultDto?> listPurchaseOrdersAsync(ListPurchaseOrdersRequestDto purchaseOrdersRequest)
    {
        ArgumentNullException.ThrowIfNull(purchaseOrdersRequest);

        return _repository.listPurchaseOrdersAsync(purchaseOrdersRequest);
    }

    public Task<GetPurchaseOrderByIdResultDto> GetPurchaseOrderByIDAsync(int purchaseOrderId)
    {

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(purchaseOrderId);

        return _repository.GetPurchaseOrderByIDAsync(purchaseOrderId);
    }
}