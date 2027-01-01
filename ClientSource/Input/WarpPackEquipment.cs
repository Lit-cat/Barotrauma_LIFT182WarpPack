
using Barotrauma;

namespace LIFT182WarpPack.Input;

internal static class WarpPackEquipment
{
    private static readonly Identifier WarpPackIdentifier =
        "LIFT182WarpPack".ToIdentifier();

    /// <summary>
    /// 检查角色是否在背包槽位装备了 Warp Pack。
    /// </summary>
    public static bool IsEquipped(Character character)
    {
        if (character == null)
        {
            return false;
        }

        return character.HasEquippedItem(
            WarpPackIdentifier,
            allowBroken: true,
            slotType: InvSlotType.Bag
        );
    }
}
