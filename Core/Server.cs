using System.Runtime.CompilerServices;
using kcp2k;

namespace Core;

public partial class Server
{
    private Dictionary<ushort, Action<int, ArraySegment<byte>>> actions;

    public Server()
    {
        var server = new KcpServerNonAlloc(OnConnected, OnData, OnDisconnected, true, false, 50);
        actions = new Dictionary<ushort, Action<int, ArraySegment<byte>>>();
        InitializeMessages();
    }

    public Action<int> OnDisconnected;
    public Action<int> OnConnected;

    private void OnData(int connectionId, ArraySegment<byte> data, KcpChannel _)
    {
        var header = data[0..1];
        var payload = data[2..];

        ushort code = (ushort)(header[1] << 8);
        code += (ushort)header[0];

        if (actions.TryGetValue(code, out var matcher))
            matcher(connectionId, payload);
    }
}
