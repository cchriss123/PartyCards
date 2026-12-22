using System.Text.Json.Serialization;

namespace PartyCards.Networking.Protocol;

[JsonConverter(typeof(JsonStringEnumConverter<MessageType>))]
public enum MessageType
{
    GameResult,
    GameNotification,
    Warning,
    SelectionRequest,
    SelectionResponse,
    TextRequest,
    TextResponse,
    JoinRequest
}