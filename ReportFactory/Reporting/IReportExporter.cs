namespace ReportFactory.Reporting;

internal interface IReportExporter
{
    string ContentType { get; }
    string FileExtension { get; }
    Task<byte[]> ExportAsync(ReportViewModel model, CancellationToken cancellationToken);
}
