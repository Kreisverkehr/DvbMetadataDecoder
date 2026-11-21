namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class Ac3Descriptor : Descriptor, IAc3Descriptor
{
    public Ac3Descriptor(ReadOnlySpan<byte> data) : base(data)
    {
        int nextFieldIndex = 3;

        if ((data[2] & 0b10000000) != 0)
        {
            ComponentType = data[nextFieldIndex];
            nextFieldIndex++;
        }

        if ((data[2] & 0b01000000) != 0)
        {
            BsId = data[nextFieldIndex];
            nextFieldIndex++;
        }

        if ((data[2] & 0b00100000) != 0)
        {
            MainId = data[nextFieldIndex];
            nextFieldIndex++;
        }

        if ((data[2] & 0b00010000) != 0)
        {
            Asvc = data[nextFieldIndex];
            nextFieldIndex++;
        }

        AdditionalInfoBytes = data[nextFieldIndex..].ToArray();
    }

    public byte? ComponentType { get; private set; }

    public byte? BsId { get; private set; }

    public byte? MainId { get; private set; }

    public byte? Asvc { get; private set; }

    public ReadOnlyMemory<byte> AdditionalInfoBytes { get; private set; }
}