namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Tables;

internal sealed class NetworkInformationTable : INetworkInformationTable
{
    public NetworkInformationTable(
        byte tableId,
        ushort networkId,
        byte versionNumber,
        IEnumerable<IServiceInformationDescriptor> descriptors,
        IEnumerable<INetworkInformationSection.ITransportStreamInfo> transportStreams)
    {
        TableId = tableId;
        NetworkId = networkId;
        VersionNumber = versionNumber;
        Descriptors = Array.AsReadOnly(descriptors.ToArray());
        TransportStreams = Array.AsReadOnly(transportStreams.ToArray());
    }

    public byte TableId { get; }

    public ushort NetworkId { get; }

    public byte VersionNumber { get; }

    public IReadOnlyCollection<IServiceInformationDescriptor> Descriptors { get; }

    public IReadOnlyCollection<INetworkInformationSection.ITransportStreamInfo> TransportStreams { get; }
}