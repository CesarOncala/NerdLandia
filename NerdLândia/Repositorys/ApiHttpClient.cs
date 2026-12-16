using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;

namespace Repositorys
{
    /// <summary>
    /// HttpClient para as APIs externas (TMDb, IGDB). Tenta IPv4 antes de IPv6:
    /// em redes sem rota IPv6 funcionando, a conexão IPv6 fica pendurada até o timeout.
    /// </summary>
    internal static class ApiHttpClient
    {
        public static HttpClient Create(string baseAddress)
        {
            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(5),
                ConnectTimeout = TimeSpan.FromSeconds(10),
                ConnectCallback = async (context, cancellationToken) =>
                {
                    var addresses = await Dns.GetHostAddressesAsync(context.DnsEndPoint.Host);
                    var ordered = addresses
                        .OrderBy(a => a.AddressFamily == AddressFamily.InterNetwork ? 0 : 1)
                        .ToArray();

                    Exception lastError = null;
                    foreach (var address in ordered)
                    {
                        var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                        try
                        {
                            await socket.ConnectAsync(new IPEndPoint(address, context.DnsEndPoint.Port), cancellationToken);
                            return new NetworkStream(socket, ownsSocket: true);
                        }
                        catch (Exception ex) when (ex is SocketException || ex is OperationCanceledException)
                        {
                            socket.Dispose();
                            lastError = ex;
                            if (cancellationToken.IsCancellationRequested) throw;
                        }
                    }

                    throw lastError ?? new SocketException((int)SocketError.HostNotFound);
                }
            };

            return new HttpClient(handler)
            {
                BaseAddress = new Uri(baseAddress),
                Timeout = TimeSpan.FromSeconds(15)
            };
        }
    }
}
