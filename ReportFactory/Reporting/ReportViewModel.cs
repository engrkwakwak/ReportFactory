namespace ReportFactory.Reporting;

internal sealed record ReportViewModel(
        string Title,
        Dictionary<string, string> Headers,
        List<Dictionary<string, object>> Rows,
        string GeneratedBy,
        DateTime GeneratedAt);
