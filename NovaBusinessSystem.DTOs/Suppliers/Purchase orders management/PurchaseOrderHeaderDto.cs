namespace  NovaBusinessSystem.DTOs.Suppliers.PurchaseOrdersManagment; 

public record PurchaseOrderHeaderDto(
    int PurchaseOrderID,
    string PurchaseOrderNo,
    string SupplierName,
    string CreatedBy,
    DateOnly OrderDate,
    DateOnly ExpectedDate,
    string Status
);