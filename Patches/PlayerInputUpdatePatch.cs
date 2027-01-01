
using Barotrauma;
using HarmonyLib;

namespace LIFT182WarpPack.Patches;

[HarmonyPatch(typeof(PlayerInput), nameof(PlayerInput.Update))]
internal static class PlayerInputUpdatePatch
{
    /// <summary>
    /// 在原版 PlayerInput.Update 执行后检测输入。
    /// </summary>
    [HarmonyPostfix]
    private static void Postfix(double deltaTime)
    {
        LIFT182WarpPack.Input.TeleportInputHandler.Update(deltaTime);
    }
}
