namespace Kreisverkehr.DvbMetadataDecoder;

public enum FecInnerScheme : byte
{
    NotDefined = 0b0000,
    Rate1_2 = 0b0001,
    Rate2_3 = 0b0010,
    Rate3_4 = 0b0011,
    Rate5_6 = 0b0100,
    Rate7_8 = 0b0101,
    Rate8_9 = 0b0110,
    Rate3_5 = 0b0111,
    Rate4_5 = 0b1000,
    Rate9_10 = 0b1001,
    NoConvolutionalCoding = 0b1111
}