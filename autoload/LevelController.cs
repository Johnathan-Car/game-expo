
using Godot;

public partial class LevelController : Node2D
{
    [Export] public int LevelId = 1;

    private float elapsedTime = 0f;
    private bool levelFinished = false;

    public override void _Process(double delta)
    {
        if (levelFinished)
            return;

        elapsedTime += (float)delta;

        // Timer UI NOT YET ADDED PROPPERLY ONLY CODE NO PHYSICAL NODE
        if (HasNode("UI/TimerLabel"))
        {
            GetNode<Label>("UI/TimerLabel").Text =
                Mathf.CeilToInt(elapsedTime).ToString();
        }
    }

    public void FinishLevel(bool star) // End of level stuff
    {
        if (levelFinished)
            return;

        levelFinished = true;

        // Record completion and time in the  GameManager
        GameManager.CompleteLevel(LevelId, elapsedTime);
        if (star)
        {
            GameManager.CollectLevelStar(LevelId);
        }

        // Return to lobby
        GetTree().ChangeSceneToFile("res://level/Lobby.tscn");
    }

    public void FinishFinalLevel(bool star)
    {
        //IF needed final level destination
        if(levelFinished)
            return;

        levelFinished = true;

        // Record completion and time in the  GameManager
        GameManager.CompleteLevel(LevelId, elapsedTime);
        if (star)
        {
            GameManager.CollectLevelStar(LevelId);
        }

        // Return to lobby
        GetTree().ChangeSceneToFile("res://level/Lobby.tscn");
    }
}
