using Barotrauma;
using Barotrauma.Plugins;
using Barotrauma.Items.Components;
using Microsoft.Xna.Framework;

namespace LIFT182WarpPack.Components;

/// <summary>
/// Warp Pack 自定义事件组件的基类。
/// 内部 StatusEffect 由原版 ItemComponent 构造函数加载。
/// </summary>
public abstract class WarpPackEventComponent : ItemComponent
{
    protected WarpPackEventComponent(
        Item item,
        ContentXElement element
    ) : base(item, element)
    {
    }

    /// <summary>
    /// 执行当前事件组件中的 StatusEffect。
    /// XML 中的 StatusEffect 使用 type="OnUse"。
    /// </summary>
    public void Play(
        Character? character = null,
        Vector2? worldPosition = null
    )
    {
        Vector2 effectWorldPosition =
            worldPosition ??
            character?.WorldPosition ??
            item.WorldPosition;

        // 1. 服务器执行 StatusEffect。
        // 负责实际游戏逻辑，例如伤害、爆炸、耐久变化。
        ApplyStatusEffects(
            ActionType.OnUse,
            1.0f,
            character,
            worldPosition: effectWorldPosition
        );

        // 2. 多人模式下，使用原版 Item 网络事件广播。
        if (GameMain.NetworkMember is { IsServer: true })
        {
            PluginServiceProvider
                .GetService<IGameNetwork>()
                .CreateVanillaEntityEvent(
                    item,
                    new Item.ApplyStatusEffectEventData(
                        ActionType.OnUse,
                        targetItemComponent: this,
                        targetCharacter: character,
                        worldPosition: effectWorldPosition
                    )
                );
        }
    }
}

/// <summary>
/// 传送开始事件。
/// </summary>
public sealed class TeleportStart : WarpPackEventComponent
{
    public TeleportStart(Item item, ContentXElement element)
        : base(item, element)
    {
    }
}

/// <summary>
/// 传送成功事件。
/// </summary>
public sealed class TeleportSuccess : WarpPackEventComponent
{
    public TeleportSuccess(Item item, ContentXElement element)
        : base(item, element)
    {
    }
}

/// <summary>
/// Condition 恢复事件。
/// </summary>
public sealed class ConditionRecovery : WarpPackEventComponent
{
    public ConditionRecovery(Item item, ContentXElement element)
        : base(item, element)
    {
    }
}

/// <summary>
/// 致死传送事件。
/// </summary>
public sealed class LethalTeleport : WarpPackEventComponent
{
    public LethalTeleport(Item item, ContentXElement element)
        : base(item, element)
    {
    }
}

public sealed class ConditionBelow45 : WarpPackEventComponent
{
    public ConditionBelow45(Item item, ContentXElement element)
        : base(item, element)
    {
    }
}