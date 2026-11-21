using System.Diagnostics;
using System.Text;
using Kreisverkehr.DvbMetadataDecoder.Extensions;

namespace Kreisverkehr.DvbMetadataDecoder.Implementations.ServiceInformation.Descriptors;

internal class ParentalRatingDescriptor : Descriptor, IParentalRatingDescriptor
{
    private readonly List<ParantalRating> _ratings = [];
    public ParentalRatingDescriptor(ReadOnlySpan<byte> data) : base(data)
    {
        foreach (var entryData in data[2..].Chunk(4))
        {
            _ratings.Add(new(entryData));
        }
    }

    public IReadOnlyCollection<IParentalRatingDescriptor.IParentalRating> Ratings => _ratings.AsReadOnly();
}

[DebuggerDisplay("{CountryCode}: {MinimumAge} years")]
internal class ParantalRating : IParentalRatingDescriptor.IParentalRating
{
    public ParantalRating(ReadOnlySpan<byte> data)
    {
        CountryCode = Encoding.ASCII.GetString(data[0..3]);
        IsUndefined = data[3] == 0x00;

        if(data[3] >= 0x01 && data[3] <=0x0F)
            MinimumAge = data[3] + 3;

        if(data[3] >= 0x10 && data[3] <= 0xFF)
        {
            IsDefinedByBroadcaster = true;
            BroadcasterDefinedValue = data[3];
        }
    }

    public string CountryCode { get; private set; }

    public bool IsUndefined { get; private set; } = false;

    public bool IsDefinedByBroadcaster { get; private set; } = false;

    public byte? BroadcasterDefinedValue { get; private set; }

    public int? MinimumAge { get; private set; }
}