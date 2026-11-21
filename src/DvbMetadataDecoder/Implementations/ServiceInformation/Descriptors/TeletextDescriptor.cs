using System.Text;
using Kreisverkehr.DvbMetadataDecoder.Extensions;

namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class TeletextDescriptor : Descriptor, ITeletextDescriptor
{
    private readonly List<TeletextInfo> _entries = [];
    public TeletextDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        foreach(var entryData in data[2..].Chunk(5))
        {
            _entries.Add(new(entryData));
        }
    }

    public IReadOnlyCollection<ITeletextDescriptor.ITeletextInfo> Entries => _entries.AsReadOnly();
}

internal class TeletextInfo : ITeletextDescriptor.ITeletextInfo
{
    public TeletextInfo(ReadOnlySpan<byte> data)
    {
        Iso639Code = Encoding.ASCII.GetString(data[0..3]);
        Type = (TeletextType)((data[3] & 0b11111000) >> 3);
        MagazineNumber = (byte)(data[3] & 0b00000111);
        PageNumber = data[4];
    }

    public string Iso639Code { get; private set; }

    public TeletextType Type { get; private set; }

    public byte MagazineNumber { get; private set; }

    public byte PageNumber { get; private set; }
}