using MiniExcelLibs;

namespace ReportFactory.Reporting.Exporters;
internal sealed class ExcelExporter : IReportExporter
{
    public string ContentType => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public string FileExtension => ".xlsx";

    public async Task<byte[]> ExportAsync(ReportViewModel model, CancellationToken cancellationToken)
    {
        using var stream = new MemoryStream();

        IEnumerable<IDictionary<string, object>> dataToExport = model.Rows.Select(row =>
        {
            var expando = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
            foreach (KeyValuePair<string, string> header in model.Headers)
            {
                object? value = row.GetValueOrDefault(header.Key);
                expando[header.Value] = value ?? string.Empty;
            }
            return expando;
        });

        await stream.SaveAsAsync(dataToExport, cancellationToken: cancellationToken);

        stream.Position = 0;

        return stream.ToArray();
    }
}
