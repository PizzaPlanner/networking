Small wrapper around [kcp2k](https://github.com/MirrorNetworking/kcp2k) that also does code generation for simple message exchange using Unity's dynamic buffers.

Example usage:
```c#
// Messages. For each T: INetMessage this library will create T.InPipe and T.OutPipe buffers
using itenet.Core;

public partial struct PingRequestMessage : INetMessage, IClientToServer
{
    public byte Identifier;
}


public partial struct PingResponseMessage : INetMessage, IServerToClient
{
    public byte Identifier;
}
```

```c#
// Send and receive
using Unity.Burst;
using Unity.Entities;

[BurstCompile]
public partial struct ClientPingSystem : ISystem
{
    public struct PingData : IComponentData
    {
        public double LastPingTimestamp;
        public double LastRTT;
        public double PreviousRTT;
        public byte LastPingId;

        public double CurrentPing => LastRTT * 0.5f;
    }

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PingRequestMessage.OutPipe>();
        state.RequireForUpdate<PingData>();
        state.EntityManager.AddComponent<PingData>(state.SystemHandle);
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state) { }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var pingData = SystemAPI.GetComponent<PingData>(state.SystemHandle);
        if (SystemAPI.TryGetSingletonBuffer<PingResponseMessage.InPipe>(out var responses))
        {
            foreach (var msg in responses)
                if (msg.Data.Identifier == pingData.LastPingId)
                {
                    pingData.PreviousRTT = pingData.LastRTT;
                    pingData.LastRTT = SystemAPI.Time.ElapsedTime - pingData.LastPingTimestamp;
                }
        }

        if (SystemAPI.Time.ElapsedTime - pingData.LastPingTimestamp > 5f)
        {
            pingData.LastPingId++;
            pingData.LastPingTimestamp = SystemAPI.Time.ElapsedTime;

            var pingBuffer = SystemAPI.GetSingletonBuffer<PingRequestMessage.OutPipe>();
            pingBuffer.Send(new PingRequestMessage { Identifier = pingData.LastPingId });
        }

        SystemAPI.SetComponent(state.SystemHandle, pingData);
    }
}
```
