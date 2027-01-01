using Barotrauma;
using HarmonyLib;
using LIFT182WarpPack.Systems;

namespace LIFT182WarpPack.Patches;

[HarmonyPatch(
    typeof(Item),
    nameof(Item.Update),
    new[] { typeof(float), typeof(Camera) }
)]
internal static class WarpPackConditionUpdatePatch
{
    [HarmonyPostfix]
    private static void Postfix(
        Item __instance,
        float deltaTime)
    {
        // 单人模式没有服务器，直接由本地更新。
        if (GameMain.NetworkMember != null)
        {
            return;
        }

        WarpPackConditionSystem.UpdateCondition(
            __instance,
            deltaTime
        );
    }
}