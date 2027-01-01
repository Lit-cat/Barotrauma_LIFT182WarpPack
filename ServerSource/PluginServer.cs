using Barotrauma;
using Barotrauma.Networking;
using HarmonyLib;
using LIFT182WarpPack.Networking;
using LIFT182WarpPack.Systems;

namespace LIFT182WarpPack;

public partial class Plugin
{
    private static Harmony? serverHarmony;

    public partial void InitProjectSpecific()
    {
        serverHarmony = new Harmony("LIFT182WarpPack.Server");
        serverHarmony.PatchAll();

        // 必须先注册网络消息头
        GameNetwork.RegisterNetworkHeaders<WarpPackNetworkHeader>();

        // 再注册消息处理器
        GameNetwork.RegisterHandler<
            WarpPackNetworkHeader,
            TeleportRequest>(
                WarpPackNetworkHeader.TeleportRequest,
                OnTeleportRequest
            );
    }

    public partial void DisposeProjectSpecific()
    {
        serverHarmony?.UnpatchSelf();
        serverHarmony = null;
    }

    private static void OnTeleportRequest(
        TeleportRequest request,
        Client client)
    {
        // 从网络请求来源取得角色，不信任客户端提供的角色信息。
        Character character = client.Character;

        if (!WarpPackConditionSystem.TryTeleport(
                character,
                request.TargetPosition,
                out byte failureCode))
        {
            SendTeleportResult(
                client,
                false,
                failureCode
            );

            return;
        }

        SendTeleportResult(
            client,
            true,
            0
        );
    }

    private static void SendTeleportResult(
        Client client,
        bool succeeded,
        byte failureCode)
    {
        GameNetwork.SendToClient(
            client,
            WarpPackNetworkHeader.TeleportResult,
            new TeleportResult(succeeded, failureCode)
        );
    }
}