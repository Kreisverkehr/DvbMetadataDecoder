namespace Kreisverkehr.DvbMetadataDecoder;

public enum HandOverType : byte
{
    IdenticalServiceInNeighbouringCountry = 0x01,
    LocalVariationOfSameService = 0x02,
    AssociatedService = 0x03
}