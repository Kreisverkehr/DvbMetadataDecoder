namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class AncillaryDataDescriptor : Descriptor, IAncillaryDataDescriptor
{
    public AncillaryDataDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        AncillaryDataIdentifier = (AncillaryDataIdentifier)data[2];
    }

    public AncillaryDataIdentifier AncillaryDataIdentifier { get; private set; }
}