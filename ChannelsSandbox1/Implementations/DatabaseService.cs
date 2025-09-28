using ChannelsSandbox1.Domain;
using ChannelsSandbox1.Interfaces;

namespace ChannelsSandbox1.Implementations;

internal class DatabaseService : IDatabaseService<ProcessedData>
{
    private readonly List<ProcessedData> _list = new(10000);
    public async Task Save(IAsyncEnumerable<ProcessedData> handledData, CancellationToken cancellationToken)
    {
        await foreach (var t in handledData.WithCancellation(cancellationToken))
        {
            _list.Add(t);
            Console.WriteLine("processed {0}", t.DataId);
        }
    }
}