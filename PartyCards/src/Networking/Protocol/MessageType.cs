using System.Text.Json.Serialization;

namespace PartyCards.Networking.Protocol;

[JsonConverter(typeof(JsonStringEnumConverter<MessageType>))]
public enum MessageType
{
    GameNotification,
    Warning,
    SelectionRequest,
    SelectionResponse,
    TextRequest,
    TextResponse,
    JoinRequest,
    GameResult,
    Status
}