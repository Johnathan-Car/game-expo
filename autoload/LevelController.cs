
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

  
        //timer
        float requiredTime = GameManager.TimeLimits[LevelId - 1];

        Label timer = GetNode<Label>("Player/UI/TimerText");

        timer.Text = $"{elapsedTime:F2} / {requiredTime:F2}s";

        if (elapsedTime > requiredTime){ 
            timer.Modulate = Colors.Red; 
        }
        else
        { 
            timer.Modulate = Colors.White; 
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

        GD.Print("Final Level total: " + GameManager.GetTotalStars() + " , collectible star " +  GameManager.HasCollectedStar(LevelId));

        // Return to lobby
        //GetTree().ChangeSceneToFile("res://level/Lobby.tscn");
        if(GameManager.GetTotalStars() < 10)
        {
            GetTree().ChangeSceneToFile("res://endings/bad_ending.tscn");
        }
        else if(GameManager.GetTotalStars() >= 10)
        {
            GetTree().ChangeSceneToFile("res://endings/good_ending.tscn");
        }
    }
}
