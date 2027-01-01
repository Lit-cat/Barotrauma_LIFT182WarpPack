
using Barotrauma;
using Barotrauma.Plugins;
using LIFT182WarpPack.Networking;
using LIFT182WarpPack.Components;
using Microsoft.Xna.Framework;

namespace LIFT182WarpPack;

public partial class Plugin : IBarotraumaPlugin
{
    public static readonly IDebugConsole DebugConsole =
        PluginServiceProvider.GetService<IDebugConsole>();

    public static readonly IGameNetwork GameNetwork =
        PluginServiceProvider.GetService<IGameNetwork>();

    public void Init()
    {
        DebugConsole.NewMessage("Plugin loaded", Color.Lime);

        // 注册 Warp Pack 自定义 ItemComponent
        PluginServiceProvider
            .GetService<IItemComponentRegistrar>()
            .RegisterItemComponents(
                typeof(TeleportStart),
                typeof(TeleportSuccess),
                typeof(ConditionRecovery),
                typeof(LethalTeleport),
                typeof(ConditionBelow45)
            );

        InitProjectSpecific();
    }

    public partial void InitProjectSpecific();

    /// <summary>
    /// 由 Client 或 Server 项目分别实现。
    /// 用于释放对应平台的专属资源。
    /// </summary>
    public partial void DisposeProjectSpecific();

    public void Dispose()
    {
        DisposeProjectSpecific();

        DebugConsole.NewMessage("Plugin unloaded", Color.Red);
    }

    public void OnContentLoaded()
    {
    }
}
