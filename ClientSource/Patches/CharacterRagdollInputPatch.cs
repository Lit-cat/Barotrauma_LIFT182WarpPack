
using Barotrauma;
using HarmonyLib;
using LIFT182WarpPack.Input;

namespace LIFT182WarpPack.Patches;

[HarmonyPatch(
    typeof(Character),
    nameof(Character.IsKeyDown),
    new[] { typeof(InputType) }
)]
internal static class CharacterRagdollInputPatch
{
    /// <summary>
    /// 屏蔽已装备 Warp Pack 的本地角色的原版布娃娃输入。
    /// </summary>
    [HarmonyPrefix]
    private static bool Prefix(
        Character __instance,
        InputType inputType,
        ref bool __result)
    {
        // 不处理其他输入类型。
        if (inputType != InputType.Ragdoll)
        {
            return true;
        }

        // 只处理当前本地受控角色。
        if (__instance != Character.Controlled)
        {
            return true;
        }

        // 未装备 Warp Pack，保留原版行为。
        if (!WarpPackEquipment.IsEquipped(__instance))
        {
            return true;
        }

        // 装备 Warp Pack 时，强制认为布娃娃键没有按下。
        __result = false;

        // 跳过原版方法。
        return false;
    }
}
