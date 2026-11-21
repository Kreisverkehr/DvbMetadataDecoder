namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class LinkageDescriptor : Descriptor, ILinkageDescriptor
{
    public LinkageDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        TransportStreamId = (ushort)((data[2] << 8) | data[3]);
        OriginalNetworkId = (ushort)((data[4] << 8) | data[5]);
        ServiceId = (ushort)((data[6] << 8) | data[7]);
        LinkageType = (LinkageType)data[8];

        int bodyLen = 0;
        if (LinkageType == LinkageType.MobileHandOver)
        {
            bodyLen = 3;
            MobileHandoverInfo = new MobileHandoverInfo(data.Slice(9, bodyLen));
        }
        else if (LinkageType == LinkageType.EventLinkage)
        {
            bodyLen = 3;
            EventLinkageInfo = new EventLinkageInfo(data.Slice(9, bodyLen));
        } else if(((byte)LinkageType) >= 0x0E && ((byte)LinkageType) <= 0x1F)
        {
            bodyLen = data[9];
            List<ExtendedEventLinkageInfo> linkageInfos = [];
            int nextEntryStart = 10;
            while(nextEntryStart < bodyLen + 10)
            {
                var entry = new ExtendedEventLinkageInfo(data[nextEntryStart..], LinkageType);
                linkageInfos.Add(entry);
                nextEntryStart += entry.Length;
            }
            ExtendedEventLinkageInfo = linkageInfos.AsReadOnly();
        }

        PrivateData = data.Slice(9 + bodyLen).ToArray();
    }

    public ushort TransportStreamId { get; private set; }

    public ushort OriginalNetworkId { get; private set; }

    public ushort ServiceId { get; private set; }

    public LinkageType LinkageType { get; private set; }

    public ILinkageDescriptor.IMobileHandoverInfo? MobileHandoverInfo { get; private set; }

    public ILinkageDescriptor.IEventLinkageInfo? EventLinkageInfo { get; private set; }

    public IReadOnlyCollection<ILinkageDescriptor.IExtendedEventLinkageInfo>? ExtendedEventLinkageInfo { get; private set; }

    public ReadOnlyMemory<byte> PrivateData { get; private set; }
}

internal class MobileHandoverInfo : ILinkageDescriptor.IMobileHandoverInfo
{
    public MobileHandoverInfo(ReadOnlySpan<byte> data)
    {
        HandOverType = (HandOverType)(data[0] >> 4);
        OriginatedFromSdt = (data[0] & 0b00000001) != 0;

        if (HandOverType == HandOverType.IdenticalServiceInNeighbouringCountry ||
            HandOverType == HandOverType.LocalVariationOfSameService ||
            HandOverType == HandOverType.AssociatedService)
        {
            NetworkId = (ushort)(data[1] << 8 | data[2]);
        }

        if (OriginatedFromNit)
        {
            InitialServiceId = (ushort)(data[NetworkId.HasValue ? 3 : 1] << 8 | data[NetworkId.HasValue ? 4 : 2]);
        }
    }

    public HandOverType HandOverType { get; private set; }

    public bool OriginatedFromSdt { get; private set; }

    public bool OriginatedFromNit => !OriginatedFromSdt;

    public ushort? NetworkId { get; private set; }

    public ushort? InitialServiceId { get; private set; }
}

internal class EventLinkageInfo : ILinkageDescriptor.IEventLinkageInfo
{
    public EventLinkageInfo(ReadOnlySpan<byte> data)
    {
        TargetEventId = (ushort)(data[0] << 8 | data[1]);
        TargetIsListed = (data[2] & 0b10000000) != 0;
        EventIsSimulcast = (data[2] & 0b01000000) != 0;
    }

    public ushort TargetEventId { get; private set; }

    public bool TargetIsListed { get; private set; }

    public bool EventIsSimulcast { get; private set; }
}

internal class ExtendedEventLinkageInfo : EventLinkageInfo, ILinkageDescriptor.IExtendedEventLinkageInfo
{
    public ExtendedEventLinkageInfo(ReadOnlySpan<byte> data, LinkageType linkageType) : base(data[0..2])
    {
        LinkType = (LinkType)(((data[2] & 0b00110000) << 4) | (byte)linkageType);
        TargetIdType = (TargetIdType)((data[2] & 0b00001100) >> 2);
        UseTargetOriginalNetworkId = (data[2] & 0b00000010) != 0;
        UseTargetServiceId = (data[2] & 0b00000001) != 0;

        if (TargetIdType == TargetIdType.UserDefinedId)
        {
            UserDefinedId = (ushort)((data[3] << 8) | data[4]);
            Length += 2;
        }
        else
        {
            int nextFieldStart = 3;
            if (TargetIdType == TargetIdType.TargetTransportStreamId)
            {
                TargetTransportStreamId = (ushort)((data[nextFieldStart] << 8) | data[nextFieldStart + 1]);
                nextFieldStart += 2;
                Length += 2;
            }

            if (UseTargetOriginalNetworkId)
            {
                TargetOriginalNetworkId = (ushort)((data[nextFieldStart] << 8) | data[nextFieldStart + 1]);
                nextFieldStart += 2;
                Length += 2;
            }

            if (UseTargetServiceId)
            {
                TargetServiceId = (ushort)((data[nextFieldStart] << 8) | data[nextFieldStart + 1]);
                Length += 2;
            }
        }
    }

    public LinkType LinkType { get; private set; }

    public TargetIdType TargetIdType { get; private set; }

    public bool UseTargetOriginalNetworkId { get; private set; }

    public bool UseTargetServiceId { get; private set; }

    public ushort? UserDefinedId { get; private set; }

    public ushort? TargetTransportStreamId { get; private set; }

    public ushort? TargetOriginalNetworkId { get; private set; }

    public ushort? TargetServiceId { get; private set; }

    internal int Length { get; private set; } = 1;
}