namespace Kreisverkehr.DvbMetadataDecoder;

public enum TargetIdType : byte
{
    TransportStreamId = 0x00,
    TargetTransportStreamId = 0x01,
    AnyTransportStreamId = 0x02,
    UserDefinedId = 0x03
}