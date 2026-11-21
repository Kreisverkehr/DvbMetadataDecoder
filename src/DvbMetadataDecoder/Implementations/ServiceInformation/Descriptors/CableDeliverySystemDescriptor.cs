using Kreisverkehr.DvbMetadataDecoder.Extensions;

namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class CableDeliverySystemDescriptor : Descriptor, ICableDeliverySystemDescriptor
{
    public CableDeliverySystemDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        uint frequencyBcd = (uint)(data[2] << 24) | (uint)(data[3] << 16) | (uint)(data[4] << 8) | data[5];
        Frequency = (decimal)Convert.BcdToUInt64(frequencyBcd) / 10000;
        FecOuter = (FecOuterScheme)(data[7] & 0b00001111);
        Modulation = (CableModulationScheme)data[8];
        uint symbolRateBcd = (uint)(data[9] << 12) | (uint)(data[10] << 4) | (uint)(data[11] >> 4);
        SymbolRate = (decimal)Convert.BcdToUInt64(symbolRateBcd) / 10000;
        FecInner = (FecInnerScheme)(data[11] & 0b00001111);
    }

    public decimal Frequency {get;private set;}

    public FecOuterScheme FecOuter {get;private set;}

    public CableModulationScheme Modulation {get;private set;}

    public decimal SymbolRate {get;private set;}

    public FecInnerScheme FecInner {get;private set;}
}