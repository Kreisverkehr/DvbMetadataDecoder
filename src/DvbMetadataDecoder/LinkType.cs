namespace Kreisverkehr.DvbMetadataDecoder;

public enum LinkType : ushort
{
    StandardDefinition = (0x00 << 8) | 0x0E,
    HighDefinition = (0x01 << 8) | 0x0E,
    FrameCompatiblePlanoStereoscopicH264Avc = (0x02 << 8) | 0x0E,
    ServiceCompatiblePlanoStereoscopicMvc = (0x03 << 8) | 0x0E,

    UltraHighDefinition = (0x00 << 8) | 0x0F,
    ServiceFrameCompatiblePlanoStereoscopic = (0x01 << 8) | 0x0F
}
