
using Godot;
using System.Collections.Generic;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    public class LevelProgress
    {
        public bool Completed = false;
        public bool TimeStar = false;
        public bool CollectStar = false;
        public float BestTime = 0f;
    }

    public static Dictionary<int, LevelProgress> Levels = new();

    // Time limits for levels 1-5, in seconds
    public static float[] TimeLimits = { 25f, 40f, 75f, 45f, 125f };

    public override void _EnterTree()
    {
        if (Instance != null && Instance != this)
        {
            QueueFree();
            return;
        }

        Instance = this;
    }

    public override void _ExitTree()
    {
        if (Instance == this)
            Instance = null;
    }

    // Initialize all 5 levels automatically
    static GameManager()
    {
        for (int i = 1; i <= 5; i++)
        {
            Levels[i] = new LevelProgress();
        }
    }

    // Called when a level is completed
    public static void CompleteLevel(int levelId, float elapsedTime)
    {
        if (!Levels.ContainsKey(levelId))
            return;

        LevelProgress level = Levels[levelId];
        level.Completed = true;

        // Record best time
        if (level.BestTime == 0f || elapsedTime < level.BestTime)
            level.BestTime = elapsedTime;

        // Earn time star if best time is within limit
        if (levelId >= 1 && levelId <= TimeLimits.Length &&
            level.BestTime <= TimeLimits[levelId - 1])
        {
            level.TimeStar = true;
        }
    }

    // Called when collectible is picked up
    public static void CollectLevelStar(int levelId)
    {
        if (Levels.ContainsKey(levelId))
            Levels[levelId].CollectStar = true;
    }

    // Check if collectible has already been collected
    public static bool HasCollectedStar(int levelId)
    {
        return Levels.ContainsKey(levelId) &&
               Levels[levelId].CollectStar;
    }

    // Get stars earned in a specific level
    public static int GetLevelStars(int levelId)
    {
        if (!Levels.ContainsKey(levelId))
            return 0;

        int stars = 0;

        if (Levels[levelId].Completed)
            stars++;

        if (Levels[levelId].TimeStar)
            stars++;

        if (Levels[levelId].CollectStar)
            stars++;

        return stars;
    }

    // Get total stars earned in the game
    public static int GetTotalStars()
    {
        int total = 0;

        foreach (var level in Levels.Values)
        {
            if (level.Completed)
                total++;

            if (level.TimeStar)
                total++;

            if (level.CollectStar)
                total++;
        }

        return total;
    }
}
