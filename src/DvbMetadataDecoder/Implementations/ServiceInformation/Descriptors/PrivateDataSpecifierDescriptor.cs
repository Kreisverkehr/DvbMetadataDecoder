namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class PrivateDataSpecifierDescriptor : Descriptor, IPrivateDataSpecifierDescriptor
{
    public PrivateDataSpecifierDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        PrivateDataSpecifier = (uint)((data[2] << 24) | (data[3] << 16) | (data[4] << 8) | data[5]);
    }

    public uint PrivateDataSpecifier { get; private set; }
}