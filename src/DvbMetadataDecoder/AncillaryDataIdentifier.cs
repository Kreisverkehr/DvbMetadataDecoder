namespace Kreisverkehr.DvbMetadataDecoder;

[Flags]
public enum AncillaryDataIdentifier : byte
{
    None = 0b00000000,

    DvdVideo = 0b00000001,
    ExtendedAncillaryData = 0b00000010,
    AnnouncementSwitchingData = 0b00000100,
    DabAncillaryData = 0b00001000,
    ScaleFactorErrorCheck = 0b00010000,
    Mpeg4AncillaryData = 0b00100000,
    RdsViaUecp = 0b01000000,

    ReservedZeroFutureUse = 0b10000000
}