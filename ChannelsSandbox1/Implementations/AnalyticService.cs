using System.Runtime.CompilerServices;
using System.Threading.Channels;
using ChannelsSandbox1.Domain;
using ChannelsSandbox1.Interfaces;

namespace ChannelsSandbox1.Implementations;

internal sealed class AnalyticService : IAnalyticService<Data, ProcessedData>
{
    private const int ChannelCapacity = 5000;
    private const int BufferSizeOfExternalSource = 1000;
    private const int MaxDegreeOfParallelism = 2;

    public IAsyncEnumerable<ProcessedData> GetProcessedData(IAsyncEnumerable<Data> data,
        CancellationToken cancellationToken)
    {
        var channelOptions = new BoundedChannelOptions(ChannelCapacity)
        {
            SingleReader = true,
            SingleWriter = MaxDegreeOfParallelism == 1
        };

        var channel = Channel.CreateBounded<ProcessedData>(channelOptions);

        Task.WhenAll(
                Enumerable.Range(0, MaxDegreeOfParallelism)
                    .Select(_ => HandleData(channel.Writer, data, cancellationToken)))
            .ContinueWith(task =>
            {
                channel.Writer.Complete(task.Exception); //todo - add some logging, also counter
            }, cancellationToken);

        return channel.Reader.ReadAllAsync(cancellationToken);
    }

    private async Task HandleData(
        ChannelWriter<ProcessedData> writer, 
        IAsyncEnumerable<Data> data,
        CancellationToken cancellationToken)
    {
        var buffer = new List<Data>(BufferSizeOfExternalSource);
        await foreach (var d in data.WithCancellation(cancellationToken))
        {
            buffer.Add(d);
            if (buffer.Count >= BufferSizeOfExternalSource)
            {
                await ProcessAnalytic(buffer, writer, cancellationToken);
                buffer.Clear();
            }
        }

        if (buffer.Any())
        {
            await ProcessAnalytic(buffer, writer, cancellationToken);
        }
    }

    private async Task ProcessAnalytic(List<Data> buffer, ChannelWriter<ProcessedData> writer, CancellationToken cancellationToken)
    {
        //todo - здесь нужно добавить счётчик с интерлокед
        IAsyncEnumerable<ProcessedDataExternal> externalData = GetExternalData(buffer.Select(d => d.Id).ToArray(), cancellationToken);

        await foreach (var external in externalData.WithCancellation(cancellationToken))
        {
            await writer.WriteAsync(ProcessedData.ToDomain(external), cancellationToken);
        }
    }

    private async IAsyncEnumerable<ProcessedDataExternal> GetExternalData(long[] buffer, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        foreach (var d in buffer)
        {
            yield return ProcessedDataExternal.ToDomain(d);
        }
    }
}