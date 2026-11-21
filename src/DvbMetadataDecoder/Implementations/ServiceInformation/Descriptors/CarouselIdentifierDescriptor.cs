namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class CarouselIdentifierDescriptor : Descriptor, ICarouselIdentifierDescriptor
{
    public CarouselIdentifierDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        CarouselId = (uint)((data[2] << 24) | (data[3] << 16) | (data[4] << 8) | data[5]);
        var formatId = data[6];

        if(formatId == 0x01)
        {
            ModuleVersion = data[7];
            ModuleId = (ushort)((data[8] << 8) | data[9]);
            BlockSize = (ushort)((data[10] << 8) | data[11]);
            ModuleSize = (uint)((data[12] << 24) | (data[13] << 16) | (data[14] << 8) | data[15]);
            CompressionMethod = data[16];
            OriginalSize = (uint)((data[17] << 24) | (data[18] << 16) | (data[19] << 8) | data[20]);
            Timeout = TimeSpan.FromSeconds(data[21]);
            ObjectKeyData = data.Slice(23, data[22]).ToArray();
            PrivateDataBytes = data.Slice(23 + data[22]).ToArray();
        }
    }

    public uint CarouselId {get;private set;}

    public byte? ModuleVersion {get;private set;}

    public ushort? ModuleId {get;private set;}

    public ushort? BlockSize {get;private set;}

    public uint? ModuleSize {get;private set;}

    public byte? CompressionMethod {get;private set;}

    public uint? OriginalSize {get;private set;}

    public TimeSpan? Timeout {get;private set;}

    public ReadOnlyMemory<byte>? ObjectKeyData {get;private set;}
    public ReadOnlyMemory<byte>? PrivateDataBytes {get;private set;}
}