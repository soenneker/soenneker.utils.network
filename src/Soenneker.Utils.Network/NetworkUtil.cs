using Microsoft.Extensions.Logging;
using Soenneker.Utils.Network.Abstract;
using System;
using System.Diagnostics.Contracts;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Soenneker.Utils.Network;

/// <inheritdoc cref="INetworkUtil" />
public sealed class NetworkUtil : INetworkUtil
{
    private static readonly Action<ILogger, int, Exception?> _logBusy = LoggerMessage.Define<int>(LogLevel.Debug, default, "{port} port IS busy");
    private static readonly Action<ILogger, int, Exception?> _logAvailable = LoggerMessage.Define<int>(LogLevel.Debug, default, "{port} port is not busy");

    private static readonly IPEndPoint _loopback = new(IPAddress.Loopback, 0);
    private readonly ILogger<NetworkUtil> _logger;

    public NetworkUtil(ILogger<NetworkUtil> logger)
    {
        _logger = logger;
    }

    [Pure]
    public bool IsPortBusy(int port)
    {
        if ((uint)port > IPEndPoint.MaxPort)
        {
            _logAvailable(_logger, port, null);
            return false;
        }

        var ipGp = IPGlobalProperties.GetIPGlobalProperties();
        IPEndPoint[] endpoints = ipGp.GetActiveTcpListeners();

        for (var i = 0; i < endpoints.Length; i++)
        {
            if (endpoints[i].Port == port)
            {
                _logBusy(_logger, port, null);
                return true;
            }
        }

        _logAvailable(_logger, port, null);
        return false;
    }

    public int GetFreePort()
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        socket.Bind(_loopback);
        socket.Listen();
        return ((IPEndPoint)socket.LocalEndPoint!).Port;
    }
}
