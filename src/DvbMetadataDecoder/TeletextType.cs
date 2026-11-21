namespace Kreisverkehr.DvbMetadataDecoder;

public enum TeletextType : byte
{
    InitialPage = 0x01,
    SubtitlePage = 0x02,
    AdditionalInformationPage = 0x03,
    ProgrammeSchedulePage = 0x04,
    SubtitlePageForHearingImpairedPeople = 0x05
}