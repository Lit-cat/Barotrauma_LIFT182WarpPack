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
        // 只允许服务器修改 Condition。
        if (GameMain.NetworkMember is not { IsServer: true })
        {
            return;
        }

        WarpPackConditionSystem.UpdateCondition(
            __instance,
            deltaTime
        );
    }
}