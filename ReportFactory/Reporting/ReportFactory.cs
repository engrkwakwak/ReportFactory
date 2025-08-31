using Microsoft.Extensions.DependencyInjection;

namespace ReportFactory.Reporting;
internal sealed class ReportFactory : IReportFactory
{
    private readonly IServiceProvider _serviceProvider;

    public ReportFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public IReportExporter CreateExporter(ExportFormat format)
    {
        return _serviceProvider.GetRequiredKeyedService<IReportExporter>(format);
    }

    public IReportGenerator CreateGenerator(ReportType type)
    {
        return _serviceProvider.GetRequiredKeyedService<IReportGenerator>(type);
    }
}
