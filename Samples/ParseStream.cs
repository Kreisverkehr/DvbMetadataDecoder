#:project ../src/DvbMetadataDecoder/DvbMetadataDecoder.csproj
#:package Microsoft.Extensions.DependencyInjection@10.0.*
#:package System.Text.Json@*
#:property PublishAot=false 

using System.Security;
using System.Text.Json;
using Kreisverkehr.DvbMetadataDecoder;
using Microsoft.Extensions.DependencyInjection;

IServiceProvider sp = new ServiceCollection()
    .AddDvbMetadataDecoder()
    .BuildServiceProvider()
;

await using var scope = sp.CreateAsyncScope();

var decoder = scope.ServiceProvider.GetRequiredService<IDvbMetadataDecoder>();
var metadataRepository = scope.ServiceProvider.GetRequiredService<IDvbMetadataRepository>();

ReadOnlyMemory<byte> data = await File.ReadAllBytesAsync(@"Samples/completemultiplex.ts");
var feedTask = decoder.FeedAsync(data);

await feedTask;

if(File.Exists("Samples/out.json"))
    File.Delete("Samples/out.json");
await JsonSerializer.SerializeAsync(File.OpenWrite("Samples/out.json"), metadataRepository);

foreach(var tagInfo in metadataRepository.GloballyUnknownDescriptors.OrderBy(g => g.Key))
    Console.WriteLine($"0x{tagInfo.Key:X2} [{tagInfo.Key:000}] ({tagInfo.Value})");
