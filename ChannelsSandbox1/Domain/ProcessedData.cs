namespace ChannelsSandbox1.Domain;

internal sealed class ProcessedData : IHandledData
{
    public string DataId { get; set; } = null!;

    public static ProcessedData ToDomain(ProcessedDataExternal data)
    {
        return new ProcessedData
        {
            DataId = data.DataId
        };
    }
}

internal sealed class ProcessedDataExternal
{
    public string DataId { get; private init; } = null!;
    
    public static ProcessedDataExternal ToDomain(long id)
    {
        return new ProcessedDataExternal
        {
            DataId = id.ToString()
        };
    }
}