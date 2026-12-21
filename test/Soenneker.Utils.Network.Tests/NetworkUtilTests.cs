using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Utils.Network.Abstract;
using Soenneker.Tests.HostedUnit;


namespace Soenneker.Utils.Network.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class NetworkUtilTests : HostedUnitTest
{
    private readonly INetworkUtil _util;

    public NetworkUtilTests(Host host) : base(host)
    {
        _util = Resolve<INetworkUtil>(true);
    }

    [Test]
    public void Invalid_port_does_not_match_any_listener()
    {
        if (_util.IsPortBusy(-1) || _util.IsPortBusy(65536))
            throw new System.InvalidOperationException("An invalid port matched a listener.");
    }

    [Test]
    public void Free_port_is_a_valid_assigned_tcp_port()
    {
        if (_util.GetFreePort() is <= 0 or > System.Net.IPEndPoint.MaxPort)
            throw new System.InvalidOperationException("Invalid assigned port.");
    }
}
