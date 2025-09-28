using ChannelsSandbox1.Domain;

namespace ChannelsSandbox1.Interfaces;

internal interface IAnalyticService<in TData, out THandledData>
    where THandledData : IHandledData
    where TData : IData
{
    IAsyncEnumerable<THandledData> GetProcessedData(IAsyncEnumerable<TData> data, CancellationToken cancellationToken);
}