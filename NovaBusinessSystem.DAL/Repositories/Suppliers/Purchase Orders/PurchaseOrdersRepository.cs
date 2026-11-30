

using System.Data;
using Microsoft.Data.SqlClient;
using NovaBusinessSystem.BL.Interfaces;
using NovaBusinessSystem.DTOs.Suppliers.PurchaseOrdersManagment;

namespace NovaBusinessSystem.DAL.Repositories;

public class PurchaseOrdersRepository : IPurchaseOrdersRepository
{
    public async Task<ListPurchaseOrdersResultDto?> listPurchaseOrdersAsync(ListPurchaseOrdersRequestDto purchaseOrdersRequest)
    {
        List<ListPurchaseOrdersResponseDto> listPurchaseOrders = new();

        using var connection = new SqlConnection(HelperDAL.HelperDAL.ConnectionString);

        using var command = new SqlCommand("[dbo].[usp_ListPurchaseOrders]", connection)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };

        command.Parameters.Add("@SearchBySupplier", System.Data.SqlDbType.NVarChar, 150)
            .Value = (object?)purchaseOrdersRequest.SearchBySupplier ?? DBNull.Value;

        command.Parameters.Add("@StatusOrder", System.Data.SqlDbType.NVarChar, 50)
            .Value = (object?)purchaseOrdersRequest.Status ?? DBNull.Value;

        SqlParameter totalOrders = new("@TotalOrders", System.Data.SqlDbType.Int)
        {
            Direction = System.Data.ParameterDirection.Output
        };

        command.Parameters.Add(totalOrders);

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            listPurchaseOrders.Add(new ListPurchaseOrdersResponseDto(
                reader.GetInt32(reader.GetOrdinal("PurchaseOrderID")),
                reader.GetString(reader.GetOrdinal("PurchaseOrderNo")),
                reader.GetString(reader.GetOrdinal("SupplierName")),
                DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("OrderDate"))),
                reader.GetString(reader.GetOrdinal("Status"))
            ));
        }

        await reader.CloseAsync();

        int totalOrdersCount = Convert.ToInt32(totalOrders.Value);
        int totalPages = (int)Math.Ceiling(totalOrdersCount / (decimal)purchaseOrdersRequest.PageSize);

        return new ListPurchaseOrdersResultDto(
            listPurchaseOrders,
            totalOrdersCount,
            purchaseOrdersRequest.PageNumber,
            purchaseOrdersRequest.PageSize,
            totalPages
        );
    }

    public async Task<GetPurchaseOrderByIdResultDto> GetPurchaseOrderByIDAsync(int orderPurchaseId)
    {
        await using var connection = new SqlConnection(HelperDAL.HelperDAL.ConnectionString);

        await using var command = new SqlCommand("[dbo].[usp_GetPurchaseOrderByID]", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@PurchaseOrderID", SqlDbType.Int).Value = orderPurchaseId;

        var totalOrderedValue = new SqlParameter("@TotalOrderdValue", SqlDbType.Decimal)
        {
            Direction = ParameterDirection.Output,
            Precision = 20,
            Scale = 2
        };

        command.Parameters.Add(totalOrderedValue);

        await connection.OpenAsync();

        PurchaseOrderHeaderDto? summary = null;
        var lines = new List<PurchaseOrderLineDto>();

        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                if (summary is null)
                {
                    summary = new PurchaseOrderHeaderDto(
                        reader.GetInt32(reader.GetOrdinal("PurchaseOrderID")),
                        reader.GetString(reader.GetOrdinal("PurchaseOrderNo")),
                        reader.GetString(reader.GetOrdinal("SupplierName")),
                        reader.GetString(reader.GetOrdinal("CreatedBy")),
                        DateOnly.FromDateTime(
                                      reader.GetDateTime(reader.GetOrdinal("OrderDate"))
                        ),
                        DateOnly.FromDateTime(
                            reader.GetDateTime(reader.GetOrdinal("ExpectedDate"))
                            ),
                        reader.GetString(reader.GetOrdinal("Status"))
                    );
                }

                lines.Add(new PurchaseOrderLineDto(
                    reader.GetString(reader.GetOrdinal("ProductName")),
                    reader.GetInt32(reader.GetOrdinal("OrderedQuantity")),
                    reader.GetDecimal(reader.GetOrdinal("UnitCost")),
                    reader.GetDecimal(reader.GetOrdinal("LineTotal"))
                ));
            }
        }

        if (summary is null)
            throw new InvalidOperationException("Purchase order has no details.");

        var totalValue = Convert.ToDecimal (totalOrderedValue.Value);

        return new GetPurchaseOrderByIdResultDto(
            summary,
            lines,
            totalValue
        );
    }

}