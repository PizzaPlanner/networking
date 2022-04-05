using System;
using System.Threading;
using Core;
using NUnit.Framework;

[assembly: NetIndexed(2)]

namespace Core.Test;

public partial struct TestMessage : INetMessage { }

public partial struct IdMessage : INetMessage
{
    public int Id;
}

public class BaseTests
{
    private const uint INTERVAL = 1;
    private const ushort PORT = 8127;

    private Server.Transport server;
    private Client.Transport client;
    private int clientId;

    // See: https://github.com/vis2k/kcp2k/blob/master/kcp2k/Assets/Tests/Editor/ClientServerTests.cs
    // But do an early out if data is available
    void ExchangeData()
    {
        bool gotNewData = false;
        server.OnData = (_) => gotNewData = true;
        client.OnData = () => gotNewData = true;
        // update serveral times to avoid flaky tests.
        // => need to update at 120 times for default maxed sized messages
        //    where it requires 120+ fragments.
        // => need to update even more often for 2x default max sized
        for (int i = 0; i < 500 && !gotNewData; ++i)
        {
            client.Transmit();
            server.Transmit();
            // update 'interval' milliseconds.
            // the lower the interval, the faster the tests will run.
            Thread.Sleep((int)INTERVAL);
        }
    }

    void WaitForConnect()
    {
        for (int i = 0; i < 500 && !client.IsConnected; ++i)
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
        WaitForConnect();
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
        Server.Hooks.Register((int _, TestMessage _) => gotStuff = true);
        client.Send(new TestMessage());
        ExchangeData();
        Assert.IsTrue(gotStuff);
    }

    [Test]
    public void ServerCanReceiveClientMessage()
    {
        bool gotStuff = false;
        Client.Hooks.Register((TestMessage _) => gotStuff = true);
        server.Send(clientId, new TestMessage());
        ExchangeData();
        Assert.IsTrue(gotStuff);
    }

    [Test]
    public void ClientCanResolvePayloadSimple()
    {
        int retreivedId = 0;
        Client.Hooks.Register((IdMessage msg) => retreivedId = msg.Id);
        server.Send(clientId, new IdMessage {Id = 25});
        ExchangeData();
        Assert.AreEqual(25, retreivedId);
    }
}
