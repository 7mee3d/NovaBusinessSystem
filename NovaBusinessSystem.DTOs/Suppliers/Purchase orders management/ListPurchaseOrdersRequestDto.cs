
using System.ComponentModel.DataAnnotations;

public record ListPurchaseOrdersRequestDto(
    string? SearchBySupplier = null,

    [RegularExpression(
        "^(Cancelled|Received|PartiallyReceived|Approved|Submitted|Draft)$",
        ErrorMessage = "Invalid purchase order status."
    )]
    string? Status = null,

    [RegularExpression(
        "^(SupplierName|OrderDate|PurchaseOrderNo|PurchaseOrderID)$",
        ErrorMessage = "Invalid sort column."
    )]
    string SortBy = "SupplierName",

    [RegularExpression(
        "^(ASC|DESC)$",
        ErrorMessage = "Sort direction must be ASC or DESC."
    )]
    string SortDirection = "ASC",

    [Range(1, int.MaxValue)]
    int PageNumber = 1,

    [Range(1, 100)]
    int PageSize = 10
);
