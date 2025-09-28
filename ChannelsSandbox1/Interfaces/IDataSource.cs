using ChannelsSandbox1.Domain;

namespace ChannelsSandbox1.Interfaces;

internal interface IDataSource
{
    IAsyncEnumerable<Data> GetData(CancellationToken cancellationToken);
}