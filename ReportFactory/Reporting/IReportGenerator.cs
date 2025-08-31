using System.Text.Json;

namespace ReportFactory.Reporting;
internal interface IReportGenerator
{
    Task<ReportViewModel> GenerateAsync(JsonElement? filters, CancellationToken cancellationToken);
}
