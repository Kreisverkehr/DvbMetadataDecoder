namespace Kreisverkehr.DvbMetadataDecoder;

public enum CableModulationScheme : byte
{
    NotDefined = 0x00,
    Qam16 = 0x01,
    Qam32 = 0x02,
    Qam64 = 0x03,
    Qam128 = 0x04,
    Qam256 = 0x05
}