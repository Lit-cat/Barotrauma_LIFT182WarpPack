using Barotrauma;
using LIFT182WarpPack.Components;
using Microsoft.Xna.Framework;

namespace LIFT182WarpPack.Systems;

internal static class WarpPackEffects
{
    public static void TeleportStart(
        Item pack,
        Character character
    )
    {
        Play<TeleportStart>(pack, character);
    }

    public static void TeleportSuccess(
        Item pack,
        Character character
    )
    {
        Play<TeleportSuccess>(pack, character);
    }

    public static void ConditionRecovery(Item pack)
    {
        Play<ConditionRecovery>(pack);
    }

    public static void LethalTeleport(
        Item pack,
        Character character
    )
    {
        Play<LethalTeleport>(pack, character);
    }

    private static void Play<T>(
        Item pack,
        Character? character = null,
        Vector2? worldPosition = null
    )
        where T : WarpPackEventComponent
    {
        if (pack == null || pack.Removed)
        {
            return;
        }

        pack.GetComponent<T>()?.Play(
            character,
            worldPosition
        );
    }
    
    public static void ConditionBelow45(
        Item pack,
        Character character
    )
    {
        Play<ConditionBelow45>(pack, character);
    }
}