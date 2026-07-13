namespace NSwag.Models;

/// <summary>
/// Selects the wire serializer used by generated Angular clients.
/// DTO fromJS(), init(), and toJSON() methods remain unchanged.
/// </summary>
public enum SerializerKind
{
    Json,
    MessagePack
}
