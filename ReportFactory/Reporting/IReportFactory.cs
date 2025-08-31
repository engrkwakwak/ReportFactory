namespace ReportFactory.Reporting;

internal interface IReportFactory
{
    IReportGenerator CreateGenerator(ReportType type);
    IReportExporter CreateExporter(ExportFormat format);
}
