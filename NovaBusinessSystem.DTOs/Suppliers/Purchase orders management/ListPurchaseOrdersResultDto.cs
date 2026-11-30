namespace NovaBusinessSystem.DTOs.Suppliers.PurchaseOrdersManagment;

public record ListPurchaseOrdersResultDto( 
    List<ListPurchaseOrdersResponseDto> PurchaseOrders,
     int TotalOrders,
     int PageSize , 
     int PageNumber , 
     int TotalPages
);
