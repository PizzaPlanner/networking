using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Core;
using NUnit.Framework;
using NUnit.Framework.Constraints;

[assembly: NetIndexed(2)]

namespace Core.Test;

public class Tests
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
        server.Start(PORT);
        server.OnConnected += (id) => clientId = id;
        client.Connect("127.0.0.1", PORT, INTERVAL);
        UpdateSeveralTimes();
        Assert.IsTrue(client.IsConnected);
    }

    [TearDown]
    public void TearDown()
    {
        client.Disconnect();
        server.Stop();
    }

    [Test]
    public void Test1()
    {
        bool gotStuff = false;
        Client.Hooks.On_NotInNamespace += (_) => gotStuff = true;
        server.Send(clientId, new NotInNamespace());
        UpdateSeveralTimes();
        Assert.IsTrue(gotStuff);
    }
}
