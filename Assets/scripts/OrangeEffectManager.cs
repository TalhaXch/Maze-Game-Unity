using System.Collections.Generic;

// Simple static manager to track how many orange enemies are affecting the player.
public static class OrangeEffectManager
{
    static HashSet<object> sources = new HashSet<object>();
    static PlayerController playerController = null;

    public static void SetPlayerController(PlayerController pc)
    {
        playerController = pc;
    }

    public static void AddOrangeSource(object src)
    {
        sources.Add(src);
        UpdatePlayer();
    }

    public static void RemoveOrangeSource(object src)
    {
        if (sources.Contains(src))
            sources.Remove(src);
        UpdatePlayer();
    }

    static void UpdatePlayer()
    {
        if (playerController != null)
            playerController.isInFunnyMode = sources.Count > 0;
    }
}
