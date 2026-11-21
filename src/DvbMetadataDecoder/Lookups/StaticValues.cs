namespace Kreisverkehr.DvbMetadataDecoder.Lookups;

internal static class StaticValues
{
    static StaticValues()
    {
        #region StreamTypes
        Dictionary<byte, StreamTypeInfo> streamTypes = new()
        {
            [0x00] = new(0x00, "ITU-T | ISO/IEC Reserved", StreamCategory.Reserved),
            [0x01] = new(0x01, "ISO/IEC 11172-2 Video", StreamCategory.Video),
            [0x02] = new(0x02, "ITU-T H.262 | ISO/IEC 13818-2 Video or ISO/IEC 11172-2 constrained parameter video stream", StreamCategory.Video),
            [0x03] = new(0x03, "ISO/IEC 11172-3 Audio", StreamCategory.Audio),
            [0x04] = new(0x04, "ISO/IEC 13818-3 Audio", StreamCategory.Audio),
            [0x05] = new(0x05, "ITU-T H.222.0 | ISO/IEC 13818-1 private_sections", StreamCategory.Data),
            [0x06] = new(0x06, "ITU-T H.222.0 | ISO/IEC 13818-1 PES packets containing private data", StreamCategory.Data),
            [0x07] = new(0x07, "ISO/IEC 13522 MHEG", StreamCategory.Data),
            [0x08] = new(0x08, "ITU-T H.222.0 | ISO/IEC 13818-1 Annex A DSM-CC", StreamCategory.Data),
            [0x09] = new(0x09, "ITU-T H.222.1", StreamCategory.Data),
            [0x0A] = new(0x0A, "ISO/IEC 13818-6 type A", StreamCategory.Data),
            [0x0B] = new(0x0B, "ISO/IEC 13818-6 type B", StreamCategory.Data),
            [0x0C] = new(0x0C, "ISO/IEC 13818-6 type C", StreamCategory.Data),
            [0x0D] = new(0x0D, "ISO/IEC 13818-6 type D", StreamCategory.Data),
            [0x0E] = new(0x0E, "ITU-T H.222.0 | ISO/IEC 13818-1 auxiliary", StreamCategory.Data),
            [0x0F] = new(0x0F, "ISO/IEC 13818-7 Audio with ADTS transport syntax", StreamCategory.Audio),
            [0x10] = new(0x10, "ISO/IEC 14496-2 Visual", StreamCategory.Video),
            [0x11] = new(0x11, "ISO/IEC 14496-3 Audio with LATM transport syntax", StreamCategory.Audio),
            [0x12] = new(0x12, "ISO/IEC 14496-1 SL-packetized or M4Mux stream carried in PES packets", StreamCategory.Data),
            [0x13] = new(0x13, "ISO/IEC 14496-1 SL-packetized or M4Mux stream carried in ISO/IEC 14496 sections", StreamCategory.Data),
            [0x14] = new(0x14, "ISO/IEC 13818-6 Synchronized Download Protocol", StreamCategory.Data),
            [0x15] = new(0x15, "Metadata carried in PES packets", StreamCategory.Metadata),
            [0x16] = new(0x16, "Metadata carried in metadata_sections", StreamCategory.Metadata),
            [0x17] = new(0x17, "Metadata carried in ISO/IEC 13818-6 Data Carousel", StreamCategory.Metadata),
            [0x18] = new(0x18, "Metadata carried in ISO/IEC 13818-6 Object Carousel", StreamCategory.Metadata),
            [0x19] = new(0x19, "Metadata carried in ISO/IEC 13818-6 Synchronized Download Protocol", StreamCategory.Metadata),
            [0x1A] = new(0x1A, "IPMP stream (ISO/IEC 13818-11)", StreamCategory.Ipmp),
            [0x1B] = new(0x1B, "AVC video stream (ITU-T H.264 | ISO/IEC 14496-10), including specified SVC, MVC, MVCD and AVC base-layer sub-bitstreams", StreamCategory.Video),
            [0x1C] = new(0x1C, "ISO/IEC 14496-3 Audio without additional transport syntax, e.g. DST, ALS and SLS", StreamCategory.Audio),
            [0x1D] = new(0x1D, "ISO/IEC 14496-17 Text", StreamCategory.Data),
            [0x1E] = new(0x1E, "Auxiliary video stream (ISO/IEC 23002-3)", StreamCategory.Video),
            [0x1F] = new(0x1F, "SVC video sub-bitstream of an AVC video stream", StreamCategory.Video),
            [0x20] = new(0x20, "MVC video sub-bitstream of an AVC video stream", StreamCategory.Video),
            [0x21] = new(0x21, "Video stream conforming to ITU-T T.800 | ISO/IEC 15444-1", StreamCategory.Video),
            [0x22] = new(0x22, "Additional-view H.262 video for service-compatible stereoscopic 3D", StreamCategory.Video),
            [0x23] = new(0x23, "Additional-view H.264 video for service-compatible stereoscopic 3D", StreamCategory.Video),
            [0x24] = new(0x24, "HEVC video stream or HEVC temporal video sub-bitstream", StreamCategory.Video),
            [0x25] = new(0x25, "HEVC temporal video subset conforming to Annex A profiles", StreamCategory.Video),
            [0x26] = new(0x26, "MVCD video sub-bitstream of an AVC video stream", StreamCategory.Video),
            [0x27] = new(0x27, "Timeline and External Media Information Stream", StreamCategory.Metadata),
            [0x28] = new(0x28, "HEVC enhancement sub-partition including TemporalId 0, Annex G profiles", StreamCategory.Video),
            [0x29] = new(0x29, "HEVC temporal enhancement sub-partition, Annex G profiles", StreamCategory.Video),
            [0x2A] = new(0x2A, "HEVC enhancement sub-partition including TemporalId 0, Annex H profiles", StreamCategory.Video),
            [0x2B] = new(0x2B, "HEVC temporal enhancement sub-partition, Annex H profiles", StreamCategory.Video),
            [0x2C] = new(0x2C, "Green access units carried in MPEG-2 sections", StreamCategory.Data),
            [0x2D] = new(0x2D, "ISO/IEC 23008-3 Audio with MHAS transport syntax – main stream", StreamCategory.Audio),
            [0x2E] = new(0x2E, "ISO/IEC 23008-3 Audio with MHAS transport syntax – auxiliary stream", StreamCategory.Audio),
            [0x2F] = new(0x2F, "Quality access units carried in sections", StreamCategory.Data),
            [0x30] = new(0x30, "Media Orchestration Access Units carried in sections", StreamCategory.Data),
            [0x31] = new(0x31, "H.265 video substream containing Motion Constrained Tile Set, parameter sets, slice headers, or a combination thereof", StreamCategory.Video),
            [0x32] = new(0x32, "JPEG XS video stream (ISO/IEC 21122-2)", StreamCategory.Video),
            [0x33] = new(0x33, "VVC video stream or VVC temporal video sub-bitstream", StreamCategory.Video),
            [0x34] = new(0x34, "VVC temporal video subset", StreamCategory.Video),
            [0x35] = new(0x35, "EVC video stream or EVC temporal video sub-bitstream", StreamCategory.Video),
            [0x36] = new(0x36, "LCEVC video stream", StreamCategory.Video),

            [0x7F] = new(0x7F, "IPMP stream", StreamCategory.Ipmp),
        };

        for(byte type = 0x37; type <= 0x7E; type ++)
        {
            streamTypes.TryAdd(type, new(type, "Reserved", StreamCategory.Reserved));
        }

        for(byte type = 0x80; type <= 0xFF; type ++)
        {
            streamTypes.TryAdd(type, new(type, "User Private", StreamCategory.UserPrivate));
        }

        StreamTypes = streamTypes.AsReadOnly();
        #endregion StreamTypes

        #region HierarchyTypes
        Dictionary<byte, string> hierarchyTypes = new()
        {
            [0x00] = "Reserved",
            [0x01] = "Spatial Scalability",
            [0x02] = "SNR Scalability",
            [0x03] = "Temporal Scalability",
            [0x04] = "Data Partitioning",
            [0x05] = "Extension Bitstream",
            [0x06] = "Private Stream",
            [0x07] = "Multi-View Profile",
            [0x08] = "Combined Scalability or MV-HEVC Sub-Partition",
            [0x09] = "MVC or MVCD Video Sub-Bitstream",
            [0x0A] = "Auxiliary picture layer as defined in Annex F of Rec. ITU-T H.265 | ISO/IEC 23008-2",
            [0x0B] = "Reserved",
            [0x0C] = "Reserved",
            [0x0D] = "Reserved",
            [0x0E] = "Reserved",
            [0x0F] = "Base layer or MVC base view sub-bitstream or AVC video sub-bitstream of MVC or HEVC temporal video sub-bitstream or HEVC base sub-partition or Base layer of MVCD base view sub-bitstream or AVC video sub-bitstream of MVCD or VVC temporal video sub-bitstream or EVC temporal video sub-bitstream"
        };
        HierarchyTypes = hierarchyTypes.AsReadOnly();
        #endregion HierarchyTypes

        #region ServiceTypes
        Dictionary<byte, DvbServiceTypeInfo> serviceTypes = new()
        {
            [0x00] = new("reserved for future use"),
            [0x01] = new("digital television service", HasVideo: true, HasAudio: true),
            [0x02] = new("digital radio sound service", HasAudio: true, IsRadio: true),
            [0x03] = new("teletext service", IsTeletext: true),
            [0x04] = new("NVOD reference service", HasVideo: true, HasAudio: true),
            [0x05] = new("NVOD time-shifted service", HasVideo: true, HasAudio: true),
            [0x06] = new("mosaic service"),
            [0x07] = new("Frequency Modulation (FM) radio service", HasAudio: true, IsRadio: true),
            [0x08] = new("DVB SRM service"),
            [0x09] = new("reserved for future use"),
            [0x0A] = new("advanced codec digital radio sound service", HasAudio: true, IsRadio: true),
            [0x0B] = new("H.264/AVC mosaic service", VideoCodec: "H.264/AVC"),
            [0x0C] = new("data broadcast service"),
            [0x0D] = new("reserved for Common Interface (CI) usage"),
            [0x0E] = new("RCS Map"),
            [0x0F] = new("RCS Forward Link Signalling (FLS)"),
            [0x10] = new("DVB Multimedia Home Platform (MHP) service"),
            [0x11] = new("HD digital television service", HasVideo: true, HasAudio: true, IsHD: true),
            [0x12] = new("reserved for future use"),
            [0x13] = new("reserved for future use"),
            [0x14] = new("reserved for future use"),
            [0x15] = new("reserved for future use"),
            [0x16] = new("H.264/AVC SD digital television service", HasVideo: true, HasAudio: true, VideoCodec: "H.264/AVC"),
            [0x17] = new("H.264/AVC SD NVOD time-shifted service", HasVideo: true, HasAudio: true, VideoCodec: "H.264/AVC"),
            [0x18] = new("H.264/AVC SD NVOD reference service", HasVideo: true, HasAudio: true, VideoCodec: "H.264/AVC"),
            [0x19] = new("H.264/AVC HD digital television service", HasVideo: true, HasAudio: true, IsHD: true, VideoCodec: "H.264/AVC"),
            [0x1A] = new("H.264/AVC HD NVOD time-shifted service", HasVideo: true, HasAudio: true, IsHD: true, VideoCodec: "H.264/AVC"),
            [0x1B] = new("H.264/AVC HD NVOD reference service", HasVideo: true, HasAudio: true, IsHD: true, VideoCodec: "H.264/AVC"),
            [0x1C] = new("H.264/AVC frame compatible plano-stereoscopic HD digital television service", HasVideo: true, HasAudio: true, IsHD: true, VideoCodec: "H.264/AVC"),
            [0x1D] = new("H.264/AVC frame compatible plano-stereoscopic HD NVOD time-shifted service", HasVideo: true, HasAudio: true, IsHD: true, VideoCodec: "H.264/AVC"),
            [0x1E] = new("H.264/AVC frame compatible plano-stereoscopic HD NVOD reference service", HasVideo: true, HasAudio: true, IsHD: true, VideoCodec: "H.264/AVC"),
            [0x1F] = new("HEVC digital television service", HasVideo: true, HasAudio: true, VideoCodec: "HEVC"),
            [0x20] = new("HEVC UHD digital television service", HasVideo: true, HasAudio: true, IsHD: true, IsUHD: true, VideoCodec: "HEVC"),
            [0x21] = new("VVC digital television service", HasVideo: true, HasAudio: true, VideoCodec: "VVC"),
            [0x22] = new("AVS3 digital television service", HasVideo: true, HasAudio: true, VideoCodec: "AVS3")
        };

        for(byte type = 0x23; type <= 0xFF; type++)
        {
            serviceTypes.TryAdd(type, new("reserved for future use"));
        }

        ServiceTypes = serviceTypes.AsReadOnly();
        #endregion ServiceTypes

        #region ContentTypes
        Dictionary<byte, DvbContentTypeInfo> contentTypes = new Dictionary<byte, DvbContentTypeInfo>
        {
            // Undefined content
            [0x00] = new("Undefined", "undefined content", DvbContentTypeKind.Undefined),

            // Movie/Drama
            [0x10] = new("Movie/Drama", "movie/drama (general)"),
            [0x11] = new("Movie/Drama", "detective/thriller"),
            [0x12] = new("Movie/Drama", "adventure/western/war"),
            [0x13] = new("Movie/Drama", "science fiction/fantasy/horror"),
            [0x14] = new("Movie/Drama", "comedy"),
            [0x15] = new("Movie/Drama", "soap/melodrama/folkloric"),
            [0x16] = new("Movie/Drama", "romance"),
            [0x17] = new("Movie/Drama", "serious/classical/religious/historical movie/drama"),
            [0x18] = new("Movie/Drama", "adult movie/drama"),

            // News/Current affairs
            [0x20] = new("News/Current affairs", "news/current affairs (general)"),
            [0x21] = new("News/Current affairs", "news/weather report"),
            [0x22] = new("News/Current affairs", "news magazine"),
            [0x23] = new("News/Current affairs", "documentary"),
            [0x24] = new("News/Current affairs", "discussion/interview/debate"),

            // Show/Game show
            [0x30] = new("Show/Game show", "show/game show (general)"),
            [0x31] = new("Show/Game show", "game show/quiz/contest"),
            [0x32] = new("Show/Game show", "variety show"),
            [0x33] = new("Show/Game show", "talk show"),

            // Sports
            [0x40] = new("Sports", "sports (general)"),
            [0x41] = new("Sports", "special events (Olympic Games, World Cup, etc.)"),
            [0x42] = new("Sports", "sports magazines"),
            [0x43] = new("Sports", "football/soccer"),
            [0x44] = new("Sports", "tennis/squash"),
            [0x45] = new("Sports", "team sports (excluding football)"),
            [0x46] = new("Sports", "athletics"),
            [0x47] = new("Sports", "motor sport"),
            [0x48] = new("Sports", "water sport"),
            [0x49] = new("Sports", "winter sports"),
            [0x4A] = new("Sports", "equestrian"),
            [0x4B] = new("Sports", "martial sports"),

            // Children's/Youth programmes
            [0x50] = new("Children's/Youth programmes", "children's/youth programmes (general)"),
            [0x51] = new("Children's/Youth programmes", "pre-school children's programmes"),
            [0x52] = new("Children's/Youth programmes", "entertainment programmes for 6 to 14"),
            [0x53] = new("Children's/Youth programmes", "entertainment programmes for 10 to 16"),
            [0x54] = new("Children's/Youth programmes", "informational/educational/school programmes"),
            [0x55] = new("Children's/Youth programmes", "cartoons/puppets"),

            // Music/Ballet/Dance
            [0x60] = new("Music/Ballet/Dance", "music/ballet/dance (general)"),
            [0x61] = new("Music/Ballet/Dance", "rock/pop"),
            [0x62] = new("Music/Ballet/Dance", "serious music/classical music"),
            [0x63] = new("Music/Ballet/Dance", "folk/traditional music"),
            [0x64] = new("Music/Ballet/Dance", "jazz"),
            [0x65] = new("Music/Ballet/Dance", "musical/opera"),
            [0x66] = new("Music/Ballet/Dance", "ballet"),

            // Arts/Culture
            [0x70] = new("Arts/Culture", "arts/culture (without music, general)"),
            [0x71] = new("Arts/Culture", "performing arts"),
            [0x72] = new("Arts/Culture", "fine arts"),
            [0x73] = new("Arts/Culture", "religion"),
            [0x74] = new("Arts/Culture", "popular culture/traditional arts"),
            [0x75] = new("Arts/Culture", "literature"),
            [0x76] = new("Arts/Culture", "film/cinema"),
            [0x77] = new("Arts/Culture", "experimental film/video"),
            [0x78] = new("Arts/Culture", "broadcasting/press"),
            [0x79] = new("Arts/Culture", "new media"),
            [0x7A] = new("Arts/Culture", "arts/culture magazines"),
            [0x7B] = new("Arts/Culture", "fashion"),

            // Social/Political issues/Economics
            [0x80] = new("Social/Political issues/Economics", "social/political issues/economics (general)"),
            [0x81] = new("Social/Political issues/Economics", "magazines/reports/documentary"),
            [0x82] = new("Social/Political issues/Economics", "economics/social advisory"),
            [0x83] = new("Social/Political issues/Economics", "remarkable people"),

            // Education/Science/Factual topics
            [0x90] = new("Education/Science/Factual topics", "education/science/factual topics (general)"),
            [0x91] = new("Education/Science/Factual topics", "nature/animals/environment"),
            [0x92] = new("Education/Science/Factual topics", "technology/natural sciences"),
            [0x93] = new("Education/Science/Factual topics", "medicine/physiology/psychology"),
            [0x94] = new("Education/Science/Factual topics", "foreign countries/expeditions"),
            [0x95] = new("Education/Science/Factual topics", "social/spiritual sciences"),
            [0x96] = new("Education/Science/Factual topics", "further education"),
            [0x97] = new("Education/Science/Factual topics", "languages"),

            // Leisure hobbies
            [0xA0] = new("Leisure hobbies", "leisure hobbies (general)"),
            [0xA1] = new("Leisure hobbies", "tourism/travel"),
            [0xA2] = new("Leisure hobbies", "handicraft"),
            [0xA3] = new("Leisure hobbies", "motoring"),
            [0xA4] = new("Leisure hobbies", "fitness and health"),
            [0xA5] = new("Leisure hobbies", "cooking"),
            [0xA6] = new("Leisure hobbies", "advertisement/shopping"),
            [0xA7] = new("Leisure hobbies", "gardening"),

            // Special characteristics
            [0xB0] = new("Special characteristics", "original language"),
            [0xB1] = new("Special characteristics", "black and white"),
            [0xB2] = new("Special characteristics", "unpublished"),
            [0xB3] = new("Special characteristics", "live broadcast"),
            [0xB4] = new("Special characteristics", "plano-stereoscopic"),
            [0xB5] = new("Special characteristics", "local or regional"),

            // Adult
            [0xC0] = new("Adult", "adult (general)")
        };

        // Add reserved and user-defined values
        for (byte level1 = 0x01; level1 <= 0x0C; level1++)
        {
            for (byte level2 = 0x09; level2 <= 0x0E; level2++)
            {
                contentTypes.TryAdd(
                    (byte)((level1 << 4) | level2),
                    new("Reserved", "reserved for future use", DvbContentTypeKind.Reserved));
            }

            contentTypes.TryAdd(
                (byte)((level1 << 4) | 0x0F),
                new("User defined", "user defined", DvbContentTypeKind.UserDefined));
        }

        // Reserved level 1: 0xD und 0xE
        for (byte level1 = 0x0D; level1 <= 0x0E; level1++)
        {
            for (byte level2 = 0x00; level2 <= 0x0F; level2++)
            {
                contentTypes.TryAdd(
                    (byte)((level1 << 4) | level2),
                    new("Reserved", "reserved for future use", DvbContentTypeKind.Reserved));
            }
        }

        // User defined level 1: 0xF
        for (byte level2 = 0x00; level2 <= 0x0F; level2++)
        {
            contentTypes.TryAdd(
                (byte)(0xF0 | level2),
                new("User defined", "user defined", DvbContentTypeKind.UserDefined));
        }

        ContentTypes = contentTypes.AsReadOnly();
        #endregion ContentTypes
    }

    internal static readonly IReadOnlyDictionary<byte, StreamTypeInfo> StreamTypes;

    internal static readonly IReadOnlyDictionary<byte, string> HierarchyTypes;

    internal static readonly IReadOnlyDictionary<byte, DvbServiceTypeInfo> ServiceTypes;

    internal static readonly IReadOnlyDictionary<byte, DvbContentTypeInfo> ContentTypes;
}
