using System.Diagnostics;
using System.Text;

namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

[DebuggerDisplay("({Iso639Code}) {EditorialClassification}")]
internal class SupplementaryAudioDescriptor : ExtensionDescriptor, ISupplementaryAudioDescriptor
{
    public SupplementaryAudioDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        IsIndependantStream = (data[3] & 0b10000000) != 0;
        EditorialClassification = (EditorialClassification)((data[3] & 0b01111100) >> 2);
        if ((data[3] & 0b00000001) != 0)
        {
            Iso639Code = Encoding.ASCII.GetString(data.Slice(4, 3));
            PrivateDataBytes = data[7..].ToArray();
        }
        else
        {
            PrivateDataBytes = data[4..].ToArray();
        }
    }

    public bool IsIndependantStream { get; private set; }

    public EditorialClassification EditorialClassification { get; private set; }

    public string? Iso639Code { get; private set; }

    public ReadOnlyMemory<byte> PrivateDataBytes { get; private set; }
}