
using Barotrauma;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace LIFT182WarpPack.Input;

internal static class TeleportInputHandler
{
    private const float HoldDuration = 0.3f;

    private static float holdTimer;

    private static bool attempted;

    public static void Update(double deltaTime)
    {
        Character character = Character.Controlled;

        if (Screen.Selected != GameMain.GameScreen ||
            character == null)
        {
            Reset();
            return;
        }

        if (!WarpPackEquipment.IsEquipped(character))
        {
            Reset();
            return;
        }

        bool spaceDown = PlayerInput.KeyDown(Keys.Space);

        if (!spaceDown)
        {
            Reset();
            return;
        }

        if (attempted)
        {
            return;
        }

        holdTimer += (float)deltaTime;

        if (holdTimer < HoldDuration)
        {
            return;
        }

        // 无论传送成功还是失败，本次按压只尝试一次。
        attempted = true;

        // 获取鼠标屏幕坐标并转换为游戏世界坐标。
        Vector2 targetPosition =
            GameMain.GameScreen.Cam.ScreenToWorld(
                PlayerInput.MousePosition
            );

        // 发起传送。
        Plugin.RequestTeleport(targetPosition);
    }

    private static void Reset()
    {
        holdTimer = 0.0f;
        attempted = false;
    }
}
