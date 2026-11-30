
namespace NovaBusinessSystem.DTOs.Suppliers.PurchaseOrdersManagment;

public record ListPurchaseOrdersResponseDto(
    int PurchaseOrderID,
    string PurchaseOrderNo,
    string SupplierName,
    DateOnly OrderDate,
    string Status
);


