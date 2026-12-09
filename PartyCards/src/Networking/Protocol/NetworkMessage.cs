using System.Text.Json;

namespace PartyCards.Networking.Protocol;

public sealed record NetworkMessage(MessageType Type, JsonElement Payload)
{
    public static NetworkMessage Create<T>(MessageType type, T payload)
    {
        return new NetworkMessage(type, JsonSerializer.SerializeToElement(payload));
    }

    public T GetPayload<T>()
    {
        return Payload.Deserialize<T>() ?? throw new JsonException("Invalid message payload.");
    }
}