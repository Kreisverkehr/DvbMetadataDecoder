using System.ComponentModel;

namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class AacDescriptor : Descriptor, IAacDescriptor
{
    public AacDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        ProfileAndLevel = data[2];
        if(data[1] > 1)
        {
            SaocDePresent = (data[3] & 0b01000000) != 0;
            int addInfoStart = 4;
            if((data[3] & 0b10000000) != 0)
            {
                AacType = data[4];
                addInfoStart = 5;
            }
            AdditionalInfoBytes = data[addInfoStart..].ToArray();
        }
    }

    public byte ProfileAndLevel {get;private set;}

    public bool? SaocDePresent {get;private set;}

    public byte? AacType {get;private set;}

    public ReadOnlyMemory<byte> AdditionalInfoBytes {get;private set;}
}