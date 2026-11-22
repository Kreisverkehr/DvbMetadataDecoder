using System.Text.Json.Serialization;
using Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Tables;

namespace Kreisverkehr.DvbMetadataDecoder;

[JsonPolymorphic(UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FallBackToNearestAncestor)]
[JsonDerivedType(typeof(IProgramAssociationTable), nameof(IProgramAssociationTable))]
[JsonDerivedType(typeof(IProgramMapTable), nameof(IProgramMapTable))]
[JsonDerivedType(typeof(IEventInformationTable), nameof(IEventInformationTable))]
[JsonDerivedType(typeof(IServiceDescriptionTable), nameof(IServiceDescriptionTable))]
[JsonDerivedType(typeof(INetworkInformationTable), nameof(INetworkInformationTable))]
public interface IServiceInformationTable;

public interface IProgramAssociationTable : IServiceInformationTable
{
    ushort TransportStreamId { get; }
    byte VersionNumber { get; }
    IReadOnlyCollection<ushort> NetworkPids { get; }
    IReadOnlyCollection<IPidAssociation> PidAssociations { get; }
    [JsonIgnore]
    IEnumerable<ushort> ProgramMapPids { get; }
}

public interface IPidAssociation : IEquatable<IPidAssociation>
{
    ushort ProgramNumber { get; }
    ushort ProgramMapPid { get; }
}

public interface IProgramMapTable : IServiceInformationTable
{
    ushort ProgramMapPid { get; }
    ushort ProgramNumber { get; }
    byte VersionNumber { get; }
    ushort PcrPid { get; }
    IReadOnlyCollection<IServiceInformationDescriptor> Descriptors { get; }
    IReadOnlyCollection<IProgramMapSection.IEsInfo> ElementaryStreams { get; }
}

public interface IEventInformationTable : IServiceInformationTable
{
    ushort ServiceId { get; }
    ushort TransportStreamId { get; }
    ushort OriginalNetworkId { get; }
    IReadOnlyCollection<IEventInformationSubtable> Subtables { get; }
    [JsonIgnore]
    IReadOnlyCollection<IEventInformationSection.IEventInformation> Events { get; }
}

public interface IServiceDescriptionTable : IServiceInformationTable
{
    byte TableId { get; }
    ushort TransportStreamId { get; }
    ushort OriginalNetworkId { get; }
    byte VersionNumber { get; }
    IReadOnlyCollection<IServiceDescriptionSection.IServiceDescription> Services { get; }
}

public interface INetworkInformationTable : IServiceInformationTable
{
    byte TableId { get; }
    ushort NetworkId { get; }
    byte VersionNumber { get; }
    IReadOnlyCollection<IServiceInformationDescriptor> Descriptors { get; }
    IReadOnlyCollection<INetworkInformationSection.ITransportStreamInfo> TransportStreams { get; }
}

public interface IEventInformationSubtable
{
    byte TableId { get; }
    byte VersionNumber { get; }
    byte LastSectionNumber { get; }
    byte LastTableId { get; }
    IReadOnlyCollection<IEventInformationSegment> Segments { get; }
    IReadOnlyCollection<IEventInformationSection.IEventInformation> Events { get; }
}

public interface IEventInformationSegment
{
    byte FirstSectionNumber { get; }
    byte LastSectionNumber { get; }
    IReadOnlyCollection<IEventInformationSection.IEventInformation> Events { get; }
}