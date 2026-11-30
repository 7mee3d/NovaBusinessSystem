
using NovaBusinessSystem.DTOs.Suppliers.PurchaseOrdersManagment;

namespace NovaBusinessSystem.BL.Interfaces ;


public interface IPurchaseOrdersRepository
{
    
    Task<ListPurchaseOrdersResultDto?> listPurchaseOrdersAsync (ListPurchaseOrdersRequestDto purchaseOrdersRequest ) ;
    Task<GetPurchaseOrderByIdResultDto> GetPurchaseOrderByIDAsync(int purchaseOrderId); 
    
    
}