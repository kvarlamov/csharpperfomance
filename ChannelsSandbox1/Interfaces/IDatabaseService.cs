using ChannelsSandbox1.Domain;

namespace ChannelsSandbox1.Interfaces;

internal interface IDatabaseService<in THandledData>
    where THandledData: IHandledData
{
    Task Save(IAsyncEnumerable<THandledData> handledData, CancellationToken cancellationToken);
}