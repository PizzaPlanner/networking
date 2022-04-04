using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Core;
using NUnit.Framework;
using NUnit.Framework.Constraints;

[assembly: NetIndexed(2)]

namespace Core.Test;

public partial struct TestMessage : INetMessage { }

public class BaseTests
{
    private const uint INTERVAL = 1;
    private const ushort PORT = 8127;

    private Server.Transport server;
    private Client.Transport client;
    private int clientId;

    // See: https://github.com/vis2k/kcp2k/blob/master/kcp2k/Assets/Tests/Editor/ClientServerTests.cs
    void UpdateSeveralTimes()
    {
        // update serveral times to avoid flaky tests.
        // => need to update at 120 times for default maxed sized messages
        //    where it requires 120+ fragments.
        // => need to update even more often for 2x default max sized
        for (int i = 0; i < 500; ++i)
        {
            client.Transmit();
            server.Transmit();
            // update 'interval' milliseconds.
            // the lower the interval, the faster the tests will run.
            Thread.Sleep((int)INTERVAL);
        }
    }

    [SetUp]
    public void Setup()
    {
        server = new Server.Transport(INTERVAL);
        client = new Client.Transport();
        server.OnConnected += (id) =>
        {
            clientId = id;
            Console.WriteLine("Test: setting clientId to "+clientId);
        };
        server.Start(PORT);
        client.Connect("127.0.0.1", PORT, INTERVAL);
        UpdateSeveralTimes();
        Assert.IsTrue(client.IsConnected);
        Assert.NotZero(clientId);
        Console.WriteLine("--- SetUp done ---");
    }

    [TearDown]
    public void TearDown()
    {
        Console.WriteLine("--- Running TearDown ---");
        client.Disconnect();
        server.Stop();
    }

    [Test]
    public void ClientCanReceiveServerMessage()
    {
        Assert.NotZero(clientId);
        bool gotStuff = false;
        Server.Hooks.On_Core_Test_TestMessage += (_, _) => gotStuff = true;
        client.Send(new TestMessage());
        UpdateSeveralTimes();
        Assert.IsTrue(gotStuff);
    }

    [Test]
    public void ServerCanReceiveClientMessage()
    {
        bool gotStuff = false;
        Client.Hooks.On_Core_Test_TestMessage += (_) => gotStuff = true;
        server.Send(clientId, new TestMessage());
        UpdateSeveralTimes();
        Assert.IsTrue(gotStuff);
    }
}
