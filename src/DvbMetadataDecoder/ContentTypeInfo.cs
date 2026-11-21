namespace Kreisverkehr.DvbMetadataDecoder;

public sealed record ContentTypeInfo(
    string Category,
    string Description,
    ContentTypeKind Kind = ContentTypeKind.Defined
);