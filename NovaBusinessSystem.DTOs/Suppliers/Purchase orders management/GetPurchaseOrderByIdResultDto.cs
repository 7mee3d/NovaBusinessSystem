namespace  NovaBusinessSystem.DTOs.Suppliers.PurchaseOrdersManagment; 

public record GetPurchaseOrderByIdResultDto(
    PurchaseOrderHeaderDto Header,
    List<PurchaseOrderLineDto> Lines,
    decimal TotalOrderedValue
);