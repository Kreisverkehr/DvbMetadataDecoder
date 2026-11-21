namespace Kreisverkehr.DvbMetadataDecoder.Lookups;

public enum DvbContentTypeKind
{
    Defined,
    Undefined,
    Reserved,
    UserDefined
}

public sealed record DvbContentTypeInfo(
    string Category,
    string Description,
    DvbContentTypeKind Kind = DvbContentTypeKind.Defined
);