using Kreisverkehr.DvbMetadataDecoder.Extensions;
using Kreisverkehr.DvbMetadataDecoder.Lookups;

namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class ContentDescriptor : Descriptor, IContentDescriptor
{
    private readonly List<ContentType> _contentTypes = [];
    public ContentDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        foreach (var entryData in data[2..].Chunk(2))
        {
            _contentTypes.Add(new(entryData));
        }
    }

    public IReadOnlyCollection<IContentDescriptor.IContentType> ContentTypes => _contentTypes.AsReadOnly();

    private class ContentType : IContentDescriptor.IContentType
    {
        private readonly byte type;
        public ContentType(ReadOnlySpan<byte> data)
        {
            type = data[0];
            UserByte = data[1];
        }

        public byte Level1Type => (byte)(type >> 4);

        public byte Level2Type => (byte)(type & 0x0F);

        public byte UserByte { get; private set; }

        public ContentTypeInfo? ContentTypeInfo => StaticValues.ContentTypes.GetValueOrDefault(type);
    }
}