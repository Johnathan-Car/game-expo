using Godot;

public partial class PlatformMovingLobby : PlatformMoving
{
    [Export] bool level1;
    [Export] bool level2;

    public override void _Ready()
    {
        base._Ready();
    }

    public override void _PhysicsProcess(double delta)
    {
        // Requirement for level1 platform
        if (level1)
        {
            if (!(GameManager.Levels[1].Completed &&
                  GameManager.Levels[2].Completed))
            {
                return;
            }
        }

        // Requirement for level2 platform
        if (level2)
        {
            if (!(GameManager.Levels[3].Completed &&
                  GameManager.Levels[4].Completed))
            {
                return;
            }
        }

        // Only move if requirements are met
        base._PhysicsProcess(delta);
    }
}