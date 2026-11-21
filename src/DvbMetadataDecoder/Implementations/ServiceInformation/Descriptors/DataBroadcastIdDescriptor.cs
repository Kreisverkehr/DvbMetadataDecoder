namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class DataBroadcastIdDescriptor : Descriptor, IDataBroadcastIdDescriptor
{
    public DataBroadcastIdDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        DataBroadcastId = (ushort)((data[2] << 8) | data[3]);
        SelectorBytes = data[3..].ToArray();
    }

    public ushort DataBroadcastId { get; private set; }

    public ReadOnlyMemory<byte> SelectorBytes { get; private set; }
}