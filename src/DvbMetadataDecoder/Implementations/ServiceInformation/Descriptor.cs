using System.Collections.Concurrent;
using System.Diagnostics;
using Kreisverkehr.DvbMetadataDecoder;
using Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation;

internal abstract class Descriptor : IServiceInformationDescriptor
{
    private byte _tag;
    private byte _length;

    protected Descriptor(ReadOnlySpan<byte> data)
    {
        _tag = data[0];
        _length = data[1];
    }

    public byte Tag => _tag;

    internal static void AddDescriptors(ReadOnlySpan<byte> data, IList<Descriptor> descriptors)
    {
        if (data.IsEmpty || data.Length < 2)
            return;

        int descriptorStart = 0;
        do
        {
            byte descriptorLength = data[descriptorStart + 1];
            descriptors.Add(CreateDescriptor(data.Slice(descriptorStart, descriptorLength + 2)));
            descriptorStart += descriptorLength + 2;

        } while (descriptorStart < data.Length);
    }

    internal static Descriptor CreateDescriptor(ReadOnlySpan<byte> data) => data[0] switch
    {
        0x02 => new VideoStreamDescriptor(data),
        0x03 => new AudioStreamDescriptor(data),
        0x04 => new HierarchyDescriptor(data),
        0x05 => new RegistrationDescriptor(data),
        0x06 => new DataStreamAlignmentDescriptor(data),
        0x07 => new TargetBackgroundGridDescriptor(data),
        0x08 => new VideoWindowDescriptor(data),
        0x09 => new ConditionalAccessDescriptor(data),
        0x0A => new Iso639LanguageDescriptor(data),
        0x0B => new SystemClockDescriptor(data),
        0x0C => new MultiplexBufferUtilizationDescriptor(data),
        0x0D => new CopyrightDescriptor(data),
        0x0E => new MaximumBitrateDescriptor(data),
        0x0F => new PrivateDataIndicatorDescriptor(data),
        0x10 => new SmoothingBufferDescriptor(data),
        0x11 => new StdDescriptor(data),
        0x12 => new IbpDescriptor(data),
        0x13 => new CarouselIdentifierDescriptor(data),
        0x1B => new Mpeg4VideoDescriptor(data),
        0x1C => new Mpeg4AudioDescriptor(data),

        0x40 => new NetworkNameDescriptor(data),
        0x44 => new CableDeliverySystemDescriptor(data),
        0x41 => new ServiceListDescriptor(data),
        0x48 => new ServiceDescriptor(data),
        0x4A => new LinkageDescriptor(data),
        0x4D => new ShortEventDescriptor(data),
        0x4E => new ExtendedEventDescriptor(data),
        0x50 => new ComponentDescriptor(data),
        0x52 => new StreamIdentifierDescriptor(data),
        0x54 => new ContentDescriptor(data),
        0x55 => new ParentalRatingDescriptor(data),
        0x56 => new TeletextDescriptor(data),
        0x59 => new SubtitlingDescriptor(data),
        0x5B => new MultilingualNetworkNameDescriptor(data),
        0x5C => new MultilingualBouquetNameDescriptor(data),
        0x5D => new MultilingualServiceNameDescriptor(data),
        0x5E => new MultilingualComponentNameDescriptor(data),
        0x5F => new PrivateDataSpecifierDescriptor(data),
        0x66 => new DataBroadcastIdDescriptor(data),
        0x69 => new ProgrammeDeliveryControlDescriptor(data),
        0x6A => new Ac3Descriptor(data),
        0x6B => new AncillaryDataDescriptor(data),
        0x7C => new AacDescriptor(data),

        0x7F => ExtensionDescriptor.CreateExtensionDescriptor(data),
        _ => new UnknownDescriptor(data)
    };

    internal static ConcurrentDictionary<ushort, ulong> UnknownDescriptors = [];
}

internal abstract class ExtensionDescriptor : Descriptor, IServiceInformationDescriptorExtension
{
    public ExtensionDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        TagExtension = data[2];
    }

    public byte TagExtension { get; private set; }

    public static ExtensionDescriptor CreateExtensionDescriptor(ReadOnlySpan<byte> data) => data[2] switch
    {
        0x06 => new SupplementaryAudioDescriptor(data),

        _ => new UnknownExtensionDescriptor(data)
    };
}

[DebuggerDisplay("Tag = {Tag}, Length = {Data.Length}")]
internal class UnknownDescriptor : Descriptor, IUnknownDescriptor
{
    public UnknownDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        Data = data[2..].ToArray();

        UnknownDescriptors.AddOrUpdate(Tag, 1, (_, i) => i + 1);
    }

    public ReadOnlyMemory<byte> Data { get; private set; }
}

[DebuggerDisplay("Tag = {Tag}, Length = {Data.Length}")]
internal class UnknownExtensionDescriptor : ExtensionDescriptor, IUnknownExtensionDescriptor
{
    public UnknownExtensionDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        SelectorBytes = data[3..].ToArray();
        UnknownDescriptors.AddOrUpdate((ushort)((Tag << 8) | TagExtension), 1, (_, i) => i + 1);
    }

    public ReadOnlyMemory<byte> SelectorBytes { get; private set; }
}