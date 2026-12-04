using LSAnalyzerAvalonia.Helper;
using LSAnalyzerAvalonia.Services;

namespace TestLSAnalyzerAvalonia.Services;

public class TestReplicestServer
{
    [Fact]
    public async Task TestServerCommunicationWorkflow()
    {
        var serverPort = TcpHelper.FreeTcpPort();
        int dataPort;
        do
        {
            dataPort = TcpHelper.FreeTcpPort();
        } while (dataPort == serverPort);
        
        ReplicestServer replicestServerService = new(serverPort, dataPort);
        
        var (resultStart, exceptionStart) = await replicestServerService.StartServer();
        
        Assert.True(resultStart);
        Assert.Null(exceptionStart);

        var (resultConnection, exceptionConnection) = replicestServerService.InitializeConnection();
        
        Assert.True(resultConnection);
        Assert.Null(exceptionConnection);
        
        Assert.True(replicestServerService.IsServerResponding());
        
        var (resultShutdown, exceptionShutDown) = replicestServerService.ShutdownServer();
        
        Assert.True(resultShutdown);
        Assert.Null(exceptionShutDown);
    }
    
    [Fact]
    public async Task TestServerConfigLeadsToError()
    {
        ReplicestServer replicestServerService = new(123456789, 987654321);
        
        await replicestServerService.StartServer();
        var (resultConnection, exceptionConnection) = replicestServerService.InitializeConnection();
        
        Assert.False(resultConnection);
        Assert.NotNull(exceptionConnection);
    }
    
    [Fact]
    public void TestIsServerRespondingWhenNotConnected()
    {
        var serverPort = TcpHelper.FreeTcpPort();
        int dataPort;
        do
        {
            dataPort = TcpHelper.FreeTcpPort();
        } while (dataPort == serverPort);
        
        ReplicestServer replicestServerService = new(serverPort, dataPort);
        
        Assert.False(replicestServerService.IsServerResponding());
        
        replicestServerService.InitializeConnection();
        replicestServerService.ShutdownServer();
    }
    
    [Fact]
    public async Task TestShutDownServerFailsWhenConnectionAlreadyClosed()
    {
        var serverPort = TcpHelper.FreeTcpPort();
        int dataPort;
        do
        {
            dataPort = TcpHelper.FreeTcpPort();
        } while (dataPort == serverPort);
        
        ReplicestServer replicestServerService = new(serverPort, dataPort);
        
        await replicestServerService.StartServer();
        replicestServerService.InitializeConnection();
        replicestServerService.ShutdownServer();
        
        Thread.Sleep(1000);
        
        var (resultShutdown, exceptionShutDown) = replicestServerService.ShutdownServer();
        
        Assert.False(resultShutdown);
        Assert.NotNull(exceptionShutDown);
    }

}