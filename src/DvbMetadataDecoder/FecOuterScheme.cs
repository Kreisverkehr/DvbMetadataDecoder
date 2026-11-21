namespace Kreisverkehr.DvbMetadataDecoder;

public enum FecOuterScheme : byte
{
    NotDefined = 0b0000,
    NoOuterFec = 0b0001,
    ReedSolomonCode = 0b0010
}