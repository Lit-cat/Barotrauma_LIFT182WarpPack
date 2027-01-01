
using Barotrauma;
using Microsoft.Xna.Framework;

namespace LIFT182WarpPack.Networking;

public enum WarpPackNetworkHeader
{
    TeleportRequest,
    TeleportResult
}

[NetworkSerialize]
public readonly record struct TeleportRequest(
    Vector2 TargetPosition
) : INetSerializableStruct;

[NetworkSerialize]
public readonly record struct TeleportResult(
    bool Succeeded,
    byte FailureCode
) : INetSerializableStruct;
