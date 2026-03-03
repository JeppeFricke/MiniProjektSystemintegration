using Airport.Models;

namespace Airport.Messaging;

public record FlyafgangEvent(
    string EventType,
    Flyafgang Flyafgang,
    DateTime Timestamp
);