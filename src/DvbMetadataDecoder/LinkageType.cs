namespace Kreisverkehr.DvbMetadataDecoder;

public enum LinkageType : byte
{
    InformationService = 0x01,
    EpgService = 0x02,
    CaReplacementService = 0x03,
    CompleteNetworkOrBouquetSi = 0x04,
    ServiceReplacementService = 0x05,
    DataBroadcastService = 0x06,
    ReturnChannelSatelliteMap = 0x07,
    MobileHandOver = 0x08,
    SystemSoftwareUpdateService = 0x09,
    TransportStreamContainingSsuBatOrNit = 0x0A,
    IpMacNotificationService = 0x0B,
    TransportStreamContainingIntBatOrNit = 0x0C,
    EventLinkage = 0x0D,

    ExtendedEventLinkage0 = 0x0E,
    ExtendedEventLinkage1 = 0x0F,
    ExtendedEventLinkage2 = 0x10,
    ExtendedEventLinkage3 = 0x11,
    ExtendedEventLinkage4 = 0x12,
    ExtendedEventLinkage5 = 0x13,
    ExtendedEventLinkage6 = 0x14,
    ExtendedEventLinkage7 = 0x15,
    ExtendedEventLinkage8 = 0x16,
    ExtendedEventLinkage9 = 0x17,
    ExtendedEventLinkage10 = 0x18,
    ExtendedEventLinkage11 = 0x19,
    ExtendedEventLinkage12 = 0x1A,
    ExtendedEventLinkage13 = 0x1B,
    ExtendedEventLinkage14 = 0x1C,
    ExtendedEventLinkage15 = 0x1D,
    ExtendedEventLinkage16 = 0x1E,
    ExtendedEventLinkage17 = 0x1F,

    DownloadableFontInfoLinkage = 0x20,
    NativeIpBootstrapMpeStream = 0x21
}