
using Barotrauma;
using Microsoft.Xna.Framework;
using LIFT182WarpPack.Components;

namespace LIFT182WarpPack.Systems;

internal static class WarpPackConditionSystem
{
    private static readonly Identifier WarpPackIdentifier =
        "LIFT182WarpPack".ToIdentifier();

    private const float TeleportCostPercentage = 0.33f;
    private const float RecoveryRate = 0.06f;
    private const float LethalThresholdPercentage = 15.0f;

    public const byte FailureCharacterInvalid = 1;
    public const byte FailureNotEquipped = 2;
    public const byte FailureInvalidPosition = 3;
    public const byte FailureInsufficientCondition = 4;
    public const byte FailureTeleportException = 5;

    public static bool TryTeleport(
        Character character,
        Vector2 targetPosition,
        out byte failureCode)
    {
        failureCode = 0;

        // 检查角色状态
        if (character == null ||
            character.Removed ||
            character.IsDead)
        {
            failureCode = FailureCharacterInvalid;
            return false;
        }

        // 检查目标坐标
        if (!float.IsFinite(targetPosition.X) ||
            !float.IsFinite(targetPosition.Y))
        {
            failureCode = FailureInvalidPosition;
            return false;
        }

        // 获取装备在背包槽位的传送背包
        Item pack = character.GetEquippedItem(
            WarpPackIdentifier,
            InvSlotType.Bag
        );

        if (pack == null)
        {
            failureCode = FailureNotEquipped;
            return false;
        }

        float maxCondition = pack.MaxCondition;

        if (!float.IsFinite(maxCondition) || maxCondition <= 0.0f)
        {
            failureCode = FailureInsufficientCondition;
            return false;
        }

        // 必须在传送前判定是否触发致死效果
        bool shouldDie =
            pack.ConditionPercentage < LethalThresholdPercentage;

        // 每次传送消耗最大 Condition 的 33%
        float teleportCost =
            maxCondition * TeleportCostPercentage;

        // 触发传送开始事件
        WarpPackEffects.TeleportStart(pack, character);

        // 执行传送
        try
        {
            character.TeleportTo(targetPosition);
            character.AnimController.BodyInRest = false;
        }
        catch
        {
            // 传送失败不扣除 Condition，也不触发死亡
            failureCode = FailureTeleportException;
            return false;
        }

        // 触发传送成功事件（此时尚未扣除 Condition）
        WarpPackEffects.TeleportSuccess(pack, character);

        // 传送成功后扣除 Condition
        // Condition 最低为 0，不允许出现负数
        pack.Condition = Math.Max(
            0.0f,
            pack.Condition - teleportCost
        );

        // 扣除耐久后，检查是否低于 45%
        if (pack.ConditionPercentage < 45.0f)
        {
            WarpPackEffects.ConditionBelow45(
                pack,
                character
            );
        }

        // 传送前 Condition 低于 15%，传送完成后触发致死事件并死亡
        if (shouldDie)
        {
            WarpPackEffects.LethalTeleport(pack, character);

            character.Kill(
                CauseOfDeathType.Unknown,
                null
            );
        }

        return true;
    }

    public static void UpdateCondition(
        Item item,
        float deltaTime)
    {
        if (item == null ||
            item.Removed ||
            item.Prefab.Identifier != WarpPackIdentifier)
        {
            return;
        }

        if (!float.IsFinite(deltaTime) || deltaTime <= 0.0f)
        {
            return;
        }

        float maxCondition = item.MaxCondition;

        if (!float.IsFinite(maxCondition) || maxCondition <= 0.0f)
        {
            return;
        }

        if (item.Condition >= maxCondition)
        {
            return;
        }

        // 每秒恢复最大 Condition 的 6%
        float recoveryAmount =
            maxCondition * RecoveryRate * deltaTime;

        float previousCondition = item.Condition;

        // Condition 最高不能超过 MaxCondition
        item.Condition = Math.Min(
            maxCondition,
            item.Condition + recoveryAmount
        );

        // 只有耐久实际增加时才触发恢复事件
        if (item.Condition > previousCondition)
        {
            WarpPackEffects.ConditionRecovery(item);
        }
    }
    public sealed class ConditionBelow45 : WarpPackEventComponent
    {
        public ConditionBelow45(Item item, ContentXElement element)
            : base(item, element)
        {
        }
    }
}
