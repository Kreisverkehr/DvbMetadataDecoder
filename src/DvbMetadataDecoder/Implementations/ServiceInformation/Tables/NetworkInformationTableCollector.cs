using System.Threading.Channels;

namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Tables;

internal sealed class NetworkInformationTableCollector : IAsyncDisposable
{
    private readonly ChannelReader<(ushort Pid, IServiceInformationSection Section)> _subscription;
    private readonly CancellationTokenSource _shutdown = new();
    private readonly Task _worker;
    private readonly Dictionary<TableKey, Candidate> _candidates = [];
    private readonly Dictionary<TableKey, INetworkInformationTable> _publishedTables = [];
    private volatile PublishedTables _published = new([], []);

    public NetworkInformationTableCollector(IServiceInformationSectionFactory sectionFactory)
    {
        _subscription = sectionFactory.Subscribe();
        _worker = ProcessSections(_shutdown.Token);
    }

    public IReadOnlyCollection<INetworkInformationTable> ActualNetworkInformationTables =>
        _published.ActualNetworkTables;

    public IReadOnlyCollection<INetworkInformationTable> OtherNetworkInformationTables =>
        _published.OtherNetworkTables;

    private async Task ProcessSections(CancellationToken cancellationToken)
    {
        while (await _subscription.WaitToReadAsync(cancellationToken))
        {
            while (!cancellationToken.IsCancellationRequested && _subscription.TryRead(out var sectionData))
            {
                var (pid, section) = sectionData;
                if (pid != 0x10 || section is not INetworkInformationSection networkInformationSection ||
                    !IsValid(networkInformationSection))
                    continue;

                ProcessSection(networkInformationSection);
            }
        }
    }

    private void ProcessSection(INetworkInformationSection section)
    {
        var key = new TableKey(section.TableId, section.NetworkId);
        if (!_candidates.TryGetValue(key, out var candidate) ||
            candidate.VersionNumber != section.VersionNumber ||
            candidate.LastSectionNumber != section.LastSectionNumber)
        {
            candidate = new(section.VersionNumber, section.LastSectionNumber);
            _candidates[key] = candidate;
        }

        candidate.Sections[section.SectionNumber] = section;
        if (candidate.IsPublished || candidate.Sections.Count != candidate.LastSectionNumber + 1)
            return;

        var sections = Enumerable.Range(0, candidate.LastSectionNumber + 1)
            .Select(sectionNumber => candidate.Sections[(byte)sectionNumber])
            .ToArray();
        var table = new NetworkInformationTable(
            key.TableId,
            key.NetworkId,
            candidate.VersionNumber,
            sections.SelectMany(candidateSection => candidateSection.Descriptors),
            sections.SelectMany(candidateSection => candidateSection.NetworkInfos));

        candidate.IsPublished = true;
        Publish(key, table);
    }

    private static bool IsValid(INetworkInformationSection section) =>
        section.IsCurrent &&
        section.TableId is 0x40 or 0x41 &&
        section.SectionNumber <= section.LastSectionNumber;

    private void Publish(TableKey key, INetworkInformationTable table)
    {
        _publishedTables[key] = table;
        var entries = _publishedTables.ToArray();
        _published = new(
            BuildTables(entries, 0x40),
            BuildTables(entries, 0x41));
    }

    private static IReadOnlyCollection<INetworkInformationTable> BuildTables(
        IEnumerable<KeyValuePair<TableKey, INetworkInformationTable>> entries,
        byte tableId)
    {
        var tables = entries
            .Where(entry => entry.Key.TableId == tableId)
            .OrderBy(entry => entry.Key.NetworkId)
            .Select(entry => entry.Value)
            .ToArray();

        return Array.AsReadOnly(tables);
    }

    public async ValueTask DisposeAsync()
    {
        _shutdown.Cancel();
        try
        {
            await _worker.ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (_shutdown.IsCancellationRequested)
        {
        }
        finally
        {
            _shutdown.Dispose();
        }
    }

    private readonly record struct TableKey(byte TableId, ushort NetworkId);

    private sealed class Candidate(byte versionNumber, byte lastSectionNumber)
    {
        public byte VersionNumber { get; } = versionNumber;

        public byte LastSectionNumber { get; } = lastSectionNumber;

        public Dictionary<byte, INetworkInformationSection> Sections { get; } = [];

        public bool IsPublished { get; set; }
    }

    private sealed record PublishedTables(
        IReadOnlyCollection<INetworkInformationTable> ActualNetworkTables,
        IReadOnlyCollection<INetworkInformationTable> OtherNetworkTables);
}