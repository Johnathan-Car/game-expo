using Godot;

public partial class Star : StaticBody2D
{
    [Export] public int LevelId = 1;

    public override void _Ready()
    {
        // If this level's star was already collected,
        // remove it when the level loads.
        if (GameManager.HasCollectedStar(LevelId))
        {
            Player player = GetTree().GetFirstNodeInGroup("player") as Player;
            player.UI.ChangeImage2("res://GameExpo Files/Assets/Items/Star.png");
            QueueFree();
        }
    }
}