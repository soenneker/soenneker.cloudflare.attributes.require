using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using System.Threading.Tasks;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Cloudflare.Attributes.Require.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class RequireCloudflareAttributeTests : HostedUnitTest
{
    public RequireCloudflareAttributeTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task LocalEnvironmentSkipsRequestLookup()
    {
        using var config = new ConfigurationManager();
        config["Environment"] = "Local";
        var subject = new RequireCloudflareFilter(NullLogger<RequireCloudflareFilter>.Instance, null!, config);
        await subject.OnAuthorizationAsync(null!);
    }
}
