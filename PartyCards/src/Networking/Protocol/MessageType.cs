using System.Text.Json.Serialization;

namespace PartyCards.Networking.Protocol;

[JsonConverter(typeof(JsonStringEnumConverter<MessageType>))]
public enum MessageType
{
    Notification,
    SelectionRequest,
    SelectionResponse,
    TextRequest,
    TextResponse,
    JoinRequest
}