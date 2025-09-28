using System.Threading.Channels;
using ChannelsSandbox1.Domain;
using ChannelsSandbox1.Interfaces;

namespace ChannelsSandbox1.Implementations;

internal sealed class DataSource : IDataSource
{
    private const int Capacity = 10000;
    public IAsyncEnumerable<Data> GetData(CancellationToken cancellationToken)
    {
        var channelOptions = new UnboundedChannelOptions
        {
            SingleReader = true
        };

        var channel = Channel.CreateUnbounded<Data>(channelOptions);

        Task
            .Run(async () =>
            {
                IAsyncEnumerable<Data> data = GetDataFromSource();
                await foreach (var d in data.WithCancellation(cancellationToken))
                {
                    await channel.Writer.WriteAsync(d, cancellationToken);
                }
            }, cancellationToken)
            .ContinueWith(task =>
            {
                channel.Writer.Complete(task.Exception);
            }, cancellationToken);

        return channel.Reader.ReadAllAsync(cancellationToken);
    }

    private async IAsyncEnumerable<Data> GetDataFromSource()
    {
        for (int i = 1; i <= Capacity; i++)
        {
            yield return Data.Create(i);
        }
    }
}