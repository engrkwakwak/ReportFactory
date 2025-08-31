using System.Text.Json;

namespace ReportFactory.Reporting.Generators;



internal sealed class InventoryReporter : IReportGenerator
{
    private sealed record InventoryFilterModel(DateTime? startDate, DateTime? endDate);

    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };
    public async Task<ReportViewModel> GenerateAsync(JsonElement? filters, CancellationToken cancellationToken)
    {
        var filterModel = new InventoryFilterModel(null, null);
        if (filters.HasValue)
        {
            try
            {
                filterModel = filters.Value.Deserialize<InventoryFilterModel>(_jsonOptions) ?? filterModel;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error deserializing filters for {nameof(InventoryReporter)}: {ex.Message}");
            }
        }

        await Task.Delay(100, cancellationToken);

        var headers = new Dictionary<string, string>
        {
            { "ProductId", "Product ID" },
            { "ProductName", "Product Name" },
            { "StockLevel", "Stock Level" },
            { "Location", "Warehouse" }
        };

        var rows = new List<Dictionary<string, object>>
        {
            new() { { "ProductId", "PROD-A1" }, { "ProductName", "Widget Pro" }, { "StockLevel", 120 }, { "Location", "WH-A" } },
            new() { { "ProductId", "PROD-B2" }, { "ProductName", "Gadget Plus" }, { "StockLevel", 75 }, { "Location", "WH-B" } },
            new() { { "ProductId", "PROD-C3" }, { "ProductName", "Thingamajig" }, { "StockLevel", 200 }, { "Location", "WH-A" } }
        };

        return new ReportViewModel(
            Title: "Current Inventory Status",
            Headers: headers,
            Rows: rows,
            GeneratedBy: "System",
            GeneratedAt: DateTime.UtcNow
        );

    }
}
