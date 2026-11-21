namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class StreamIdentifierDescriptor : Descriptor, IStreamIdentifierDescriptor
{
    public StreamIdentifierDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        ComponentTag = data[2];
    }

    public byte ComponentTag { get; private set; }
}