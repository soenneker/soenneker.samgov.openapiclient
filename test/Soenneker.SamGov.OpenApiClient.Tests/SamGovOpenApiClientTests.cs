using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.SamGov.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class SamGovOpenApiClientTests : HostedUnitTest
{
    public SamGovOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task BuildsProviderRequest()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new SamGovOpenApiClient(adapter);
        var request = client.V2.Search.ToGetRequestInformation(q => { q.QueryParameters.Limit = "10"; q.QueryParameters.Offset = "0"; q.QueryParameters.PostedFrom = "12/01/2026"; q.QueryParameters.PostedTo = "12/05/2026"; });
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://api.sam.gov/opportunities/v2/search?limit=10&offset=0&postedFrom=12%2F01%2F2026&postedTo=12%2F05%2F2026");
    }
}
