
using Barotrauma;
using HarmonyLib;
using LIFT182WarpPack.Networking;
using LIFT182WarpPack.Systems;
using Microsoft.Xna.Framework;

namespace LIFT182WarpPack;

public partial class Plugin
{
    private static Harmony? harmony;

    public partial void InitProjectSpecific()
    {
        harmony = new Harmony("LIFT182WarpPack.Client");
        harmony.PatchAll();

        // 必须先注册网络消息头
        GameNetwork.RegisterNetworkHeaders<WarpPackNetworkHeader>();

        // 再注册消息处理器
        GameNetwork.RegisterHandler<
            WarpPackNetworkHeader,
            TeleportResult>(
                WarpPackNetworkHeader.TeleportResult,
                OnTeleportResult
            );
    }

    public partial void DisposeProjectSpecific()
    {
        harmony?.UnpatchSelf();
        harmony = null;
    }

    public static void RequestTeleport(Vector2 targetPosition)
    {
        if (!float.IsFinite(targetPosition.X) ||
            !float.IsFinite(targetPosition.Y))
        {
            return;
        }

        // 多人客户端：请求服务器执行。
        if (GameMain.NetworkMember is { IsClient: true })
        {
            GameNetwork.Send(
                WarpPackNetworkHeader.TeleportRequest,
                new TeleportRequest(targetPosition)
            );

            return;
        }

        // 单人模式：本地执行。
        Character character = Character.Controlled;

        WarpPackConditionSystem.TryTeleport(
            character,
            targetPosition,
            out _
        );
    }

    private static void OnTeleportResult(TeleportResult result)
    {
        // 接收服务器传送结果。
        // 暂不进行客户端调试输出。
    }
}
