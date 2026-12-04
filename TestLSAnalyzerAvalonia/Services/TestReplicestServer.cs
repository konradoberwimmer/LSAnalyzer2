using LSAnalyzerAvalonia.Helper;
using LSAnalyzerAvalonia.Services;
using Polly;
using Xunit.Sdk;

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
        
        Assert.Null(exceptionStart);
        Assert.True(resultStart);

        Policy.Handle<NullException>().WaitAndRetry(50, _ => TimeSpan.FromMilliseconds(100)).Execute(() =>
        { 
            var (resultConnection, exceptionConnection) = replicestServerService.InitializeConnection();
            Assert.Null(exceptionConnection);
            Assert.True(resultConnection);
        });

        Assert.True(replicestServerService.IsServerResponding());
        
        var (resultShutdown, exceptionShutDown) = replicestServerService.ShutdownServer();
        
        Assert.Null(exceptionShutDown);
        Assert.True(resultShutdown);
    }
    
    [Fact]
    public async Task TestServerConfigLeadsToError()
    {
        ReplicestServer replicestServerService = new(123456789, 987654321);
        
        var (resultStart, exceptionStart) = await replicestServerService.StartServer();
        
        Assert.Null(exceptionStart);
        Assert.True(resultStart);
        
        Thread.Sleep(1000);
        
        var (resultConnection, exceptionConnection) = replicestServerService.InitializeConnection();
        
        Assert.False(resultConnection);
        Assert.NotNull(exceptionConnection);
    }
    
    [Fact]
    public async Task TestIsServerRespondingWhenNotConnected()
    {
        var serverPort = TcpHelper.FreeTcpPort();
        int dataPort;
        do
        {
            dataPort = TcpHelper.FreeTcpPort();
        } while (dataPort == serverPort);
        
        ReplicestServer replicestServerService = new(serverPort, dataPort);
        
        var (resultStart, exceptionStart) = await replicestServerService.StartServer();
        
        Assert.Null(exceptionStart);
        Assert.True(resultStart);
        
        Thread.Sleep(1000);
        
        Assert.False(replicestServerService.IsServerResponding());
        
        Policy.Handle<NullException>().WaitAndRetry(50, _ => TimeSpan.FromMilliseconds(100)).Execute(() =>
        { 
            var (_, exceptionConnection) = replicestServerService.InitializeConnection();
            Assert.Null(exceptionConnection);
        });
        
        replicestServerService.ShutdownServer();
    }
}