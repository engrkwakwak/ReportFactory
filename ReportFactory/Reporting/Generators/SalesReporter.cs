namespace ReportFactory.Reporting.Generators;

internal sealed class SalesReporter : IReportGenerator
{
    public async Task<ReportViewModel> GenerateAsync(CancellationToken cancellationToken)
    {
        // Simulate report generation
        await Task.Delay(150, cancellationToken);

        var headers = new Dictionary<string, string>
        {
            { "OrderId", "Order ID" },
            { "CustomerName", "Customer" },
            { "Amount", "Amount" },
            { "OrderDate", "Date" }
        };

        var rows = new List<Dictionary<string, object>>
        {
            new() { { "OrderId", "ORD-001" }, { "CustomerName", "Contoso Ltd" }, { "Amount", 1500.75 }, { "OrderDate", new DateTime(2024, 7, 1, 0, 0 , 0, DateTimeKind.Utc) } },
            new() { { "OrderId", "ORD-002" }, { "CustomerName", "Northwind Traders" }, { "Amount", 850.00 }, { "OrderDate", new DateTime(2024, 7, 2, 0, 0, 0, DateTimeKind.Utc) } },
            new() { { "OrderId", "ORD-003" }, { "CustomerName", "Adventure Works" }, { "Amount", 2345.50 }, { "OrderDate", new DateTime(2024, 7, 3, 0, 0, 0, DateTimeKind.Utc) } }
        };

        return new ReportViewModel(
            Title: "Quarterly Sales Report",
            Headers: headers,
            Rows: rows,
            GeneratedBy: "System",
            GeneratedAt: DateTime.UtcNow
        );
    }

}
