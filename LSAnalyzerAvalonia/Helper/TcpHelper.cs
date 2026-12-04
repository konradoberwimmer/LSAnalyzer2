using System.Net;
using System.Net.Sockets;

namespace LSAnalyzerAvalonia.Helper;

public class TcpHelper
{
    // Source - https://stackoverflow.com/a/150974
    // Posted by TheSeeker, modified by community. See post 'Timeline' for change history
    // Retrieved 2026-12-03, License - CC BY-SA 3.0
    public static int FreeTcpPort()
    {
        TcpListener l = new(IPAddress.Loopback, 0);
        l.Start();
        var port = ((IPEndPoint)l.LocalEndpoint).Port;
        l.Stop();
        return port;
    }
}