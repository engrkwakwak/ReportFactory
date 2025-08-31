using Microsoft.Extensions.DependencyInjection;
using ReportFactory.Reporting;
using ReportFactory.Reporting.Exporters;
using ReportFactory.Reporting.Generators;

namespace ReportFactory;
internal static class DependencyInjection
{
    public static IServiceCollection AddReportServices(this IServiceCollection services)
    {
        services.AddScoped<IReportFactory, Reporting.ReportFactory>();

        services.AddKeyedScoped<IReportGenerator, InventoryReporter>(ReportType.Inventory);
        services.AddKeyedScoped<IReportGenerator, SalesReporter>(ReportType.Sales);

        services.AddKeyedScoped<IReportExporter, PdfExporter>(ExportFormat.Pdf);
        services.AddKeyedScoped<IReportExporter, ExcelExporter>(ExportFormat.Excel);

        return services;
    }
}
