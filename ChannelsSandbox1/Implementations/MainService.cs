using ChannelsSandbox1.Domain;
using ChannelsSandbox1.Interfaces;

namespace ChannelsSandbox1.Implementations;

internal sealed class MainService : IMainService
{
    private readonly IDataSource _dataSource;
    private readonly IAnalyticService<Data, ProcessedData> _analyticService;
    private readonly IDatabaseService<ProcessedData> _databaseService;

    public MainService(IDataSource dataSource, IAnalyticService<Data, ProcessedData> analyticService, IDatabaseService<ProcessedData> databaseService)
    {
        _dataSource = dataSource;
        _analyticService = analyticService;
        _databaseService = databaseService;
    }
    
    public async Task Analytic(CancellationToken cancellationToken)
    {
        IAsyncEnumerable<Data> data = _dataSource.GetData(cancellationToken);
        IAsyncEnumerable<ProcessedData> processedData = _analyticService.GetProcessedData(data, cancellationToken);
        await _databaseService.Save(processedData, cancellationToken); //todo - реализовать имитацию записи в БД
    }
}