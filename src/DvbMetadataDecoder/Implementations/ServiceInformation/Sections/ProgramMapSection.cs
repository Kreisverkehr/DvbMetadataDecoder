using Kreisverkehr.DvbMetadataDecoder;
using Kreisverkehr.DvbMetadataDecoder.Extensions;
using Kreisverkehr.DvbMetadataDecoder.Lookups;

namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Sections;

internal class ProgramMapSection : Section, IProgramMapSection
{
    private readonly ushort _pcrPid;
    private readonly ushort _programInfoLength;
    private readonly List<Descriptor> _descriptors = [];
    private readonly List<EsInfo> _esInfos = [];

    public ProgramMapSection(ReadOnlySpan<byte> data) : base(data)
    {
        ProgramNumber = (ushort)((data[3] << 8) | data[4]);

        var bodyData = GetDataPart(data);

        _pcrPid = (ushort)(((bodyData[0] & 0b00011111) << 8) | bodyData[1]);
        _programInfoLength = (ushort)(((bodyData[2] & 0b00001111) << 8) | bodyData[3]);
        Descriptor.AddDescriptors(bodyData.Slice(4, _programInfoLength), _descriptors);

        int startOfItem = _programInfoLength + 4;
        while (startOfItem < bodyData.Length)
        {
            int itemLength = (ushort)(((bodyData[startOfItem + 3] & 0b00001111) << 8) | bodyData[startOfItem + 4]) + 5;
            _esInfos.Add(new EsInfo(bodyData.Slice(startOfItem, itemLength)));
            startOfItem += itemLength;
        }
    }

    public ushort ProgramNumber { get; private set; }
    public ushort PcrPid => _pcrPid;
    public IReadOnlyCollection<IServiceInformationDescriptor> Descriptors => _descriptors.AsReadOnly();
    public IReadOnlyCollection<IProgramMapSection.IEsInfo> EsInfos => _esInfos.AsReadOnly();

    private class EsInfo : IProgramMapSection.IEsInfo
    {
        private readonly byte _streamType;
        private readonly ushort _elementaryPid;
        private readonly List<Descriptor> _descriptors = [];

        public EsInfo(ReadOnlySpan<byte> data)
        {
            _streamType = data[0];
            _elementaryPid = (ushort)(((data[1] & 0b00011111) << 8) | data[2]);

            var esInfoLength = (ushort)(((data[3] & 0b00001111) << 8) | data[4]);
            Descriptor.AddDescriptors(data.Slice(5, esInfoLength), _descriptors);
        }

        public StreamTypeInfo StreamType => StaticValues.StreamTypes.GetValueOrDefault(_streamType) ?? new(_streamType, string.Empty, StreamCategory.Unknown);
        public ushort ElementaryPid => _elementaryPid;
        public IReadOnlyCollection<IServiceInformationDescriptor> Descriptors => _descriptors.AsReadOnly();
    }
}
