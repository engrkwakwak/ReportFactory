using Microsoft.Extensions.DependencyInjection;
using QuestPDF.Infrastructure;
using ReportFactory;
using ReportFactory.Reporting;

QuestPDF.Settings.License = LicenseType.Community;

var services = new ServiceCollection();
services.AddReportServices();

using ServiceProvider serviceProvider = services.BuildServiceProvider();

IReportFactory reportFactory = serviceProvider.GetRequiredService<IReportFactory>();

try
{
    IReportGenerator generator = reportFactory.CreateGenerator(ReportType.Sales);
    IReportExporter exporter = reportFactory.CreateExporter(ExportFormat.Excel);

    Console.WriteLine($"Generating report for {ReportType.Sales}");
    ReportViewModel report = await generator.GenerateAsync(CancellationToken.None);

    Console.WriteLine($"Exporting to pdf {ExportFormat.Pdf}");
    byte[] pdfBytes = await exporter.ExportAsync(report, CancellationToken.None);

    await File.WriteAllBytesAsync($"{report.Title}.{exporter.FileExtension}", pdfBytes);
    Console.WriteLine($"Report generated successfully! Size: {pdfBytes.Length}");
    Console.WriteLine($"PDF saved to: {Path.GetFullPath(report.Title)}");
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}