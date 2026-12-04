using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace LSAnalyzerAvalonia.Services;

public class ReplicestServer(int serverPort, int dataPort) : IReplicestServer
{
    private TcpClient? _client;

    public async Task<(bool success, Exception? exception)> StartServer()
    {
        try
        {
            Process.Start(Path.Combine(AppContext.BaseDirectory, "release", "replicest_server"), $"-s {serverPort} -d {dataPort}");
            
            return (true, null);
        }
        catch (Exception exception)
        {
            return (false, exception);
        }
    }

    public (bool success, Exception? exception) InitializeConnection()
    {
        try
        {
            _client = new TcpClient("localhost", serverPort);
        }
        catch (Exception exception)
        {
            return (false, exception);
        }

        return (true, null);
    }
    
    public bool IsServerResponding()
    {
        if (_client == null) return false;
        
        var stream = _client.GetStream();
        StreamReader reader = new(stream, Encoding.UTF8);
        StreamWriter writer = new(stream, Encoding.UTF8);
        
        writer.WriteLine("dummy command");
        writer.Flush();
        var response = reader.ReadLine();
        
        return response == "unknown";
    }

    public (bool success, Exception? exception) ShutdownServer()
    {
        try
        {
            if (_client == null) return (false, null);
            
            var stream = _client.GetStream();
            StreamWriter writer = new(stream, Encoding.UTF8);
            
            writer.WriteLine("shutdown");
            writer.Flush();
            _client.Close();
            _client.Dispose();
            _client = null;
        
            return (true, null);
        }
        catch (Exception exception)
        {
            return (false, exception);
        }
    }
}