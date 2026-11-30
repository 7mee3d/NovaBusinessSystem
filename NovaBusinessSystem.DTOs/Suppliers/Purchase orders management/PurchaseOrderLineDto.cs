namespace  NovaBusinessSystem.DTOs.Suppliers.PurchaseOrdersManagment; 

public record PurchaseOrderLineDto(
    string ProductName,
    int OrderedQuantity,
    decimal UnitCost,
    decimal LineTotal
);