namespace Kreisverkehr.DvbMetadataDecoder;

public enum EditorialClassification : byte
{
    MainAudio = 0x00,
    AudioDescriptionForVisuallyImpaired = 0x01,
    CleanAudioForHearingImpaired = 0x02,
    SpokenSubtitlesForVisuallyImpaired = 0x03,
    DependentParametricDataStream = 0x04,
    UnspecificSupplementaryAudioForGeneralAudience = 0x17
}