namespace ChannelsSandbox1.Domain;

internal sealed class Data : IData
{
    public long Id { get; private init; }

    public static Data Create(long id)
    {
        return new Data
        {
            Id = id
        };
    }
}