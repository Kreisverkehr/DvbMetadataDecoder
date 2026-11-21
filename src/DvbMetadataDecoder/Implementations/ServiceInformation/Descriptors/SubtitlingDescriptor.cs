using System.Text;
using Kreisverkehr.DvbMetadataDecoder.Extensions;
using Microsoft.Extensions.Logging;

namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class SubtitlingDescriptor : Descriptor, ISubtitlingDescriptor
{
    private readonly List<SubtitlingInfo> _entries = [];

    public SubtitlingDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        foreach(var entryData in data[2..].Chunk(8))
        {
            _entries.Add(new(entryData));
        }
    }

    public IReadOnlyCollection<ISubtitlingDescriptor.ISubtitlingInfo> Entries => _entries.AsReadOnly();
}

internal class SubtitlingInfo : ISubtitlingDescriptor.ISubtitlingInfo
{
    public SubtitlingInfo(ReadOnlySpan<byte> data)
    {
        Iso639Code = Encoding.ASCII.GetString(data[0..3]);
        SubtitlingType = data[3];
        CompositionPageId = (ushort)((data[4] << 8) | data[5]);
        AncillaryPageId = (ushort)((data[6] << 8) | data[7]);
    }

    public string Iso639Code {get;private set;}

    public byte SubtitlingType {get;private set;}

    public ushort CompositionPageId {get;private set;}

    public ushort AncillaryPageId {get;private set;}
}