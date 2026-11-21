namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class ProgrammeDeliveryControlDescriptor : Descriptor, IProgrammeDeliveryControlDescriptor
{
    public ProgrammeDeliveryControlDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        ProgrammeIdentificationLabel = new(
            Day: (byte)(((data[2] & 0b00001111) << 1) | (data[3] >> 7)),
            Month: (byte)((data[3] & 0b01111000) >> 3),
            Hour: (byte)(((data[3] & 0b00000111) << 2) | (data[4] >> 6)),
            Minute: (byte)(data[4] & 0b00111111)
        );
    }

    public ProgrammeIdentificationLabel ProgrammeIdentificationLabel { get; private set; }
}