
using Godot;

public partial class LobbyDoor : Area2D
{
    [Export] public int DoorLevelId = 1;
    [Export] public PackedScene LevelScene;

    private AnimatedSprite2D _animatedSprite;
    private Label _prompt;

    private bool _playerNearby = false;
    private bool _isUnlocked = false;
    private AudioStreamPlayer _doorReadySoundEffect;

    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _prompt = GetNode<Label>("Prompt");

        _prompt.Visible = false;

        _doorReadySoundEffect = GetNode<AudioStreamPlayer>("DoorReadySoundEffect");

        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;

        UpdateDoorState();
    }

    public override void _Process(double delta)
    {
        UpdateDoorState();

        if (!_playerNearby || !_isUnlocked)
            return;

        if (Input.IsActionJustPressed("interact"))
        {
            EnterLevel();
        }
    }

    private void UpdateDoorState()
    {
        // Level 1 is always unlocked
        if (DoorLevelId == 1)
        {
            _isUnlocked = true;
        }
        // Other levels unlock when the previous level is completed
        else
        {
            _isUnlocked =
                GameManager.Levels.ContainsKey(DoorLevelId - 1) &&
                GameManager.Levels[DoorLevelId - 1].Completed;
        }

        if (_isUnlocked)
        {
            // Door open when player is nearby, otherwise unlocked idle frames
            if (_playerNearby)
            {
                _doorReadySoundEffect.Play();
                _animatedSprite.Play("open");
            }
            else
                _animatedSprite.Play("unlock");
        }
        else
        {
            _animatedSprite.Play("locked");
        }

        UpdatePrompt();
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!body.IsInGroup("player"))
            return;
        _playerNearby = true;
        UpdateDoorState();
    }

    private void OnBodyExited(Node2D body)
    {
        if (!body.IsInGroup("player"))
            return;

        _playerNearby = false;
        UpdateDoorState();
    }

    private void UpdatePrompt()
    {
        if (!_playerNearby)
        {
            _prompt.Visible = false;
        }
        else if (_isUnlocked)
        {
            bool hasController = Input.GetConnectedJoypads().Count > 0;
            if (hasController) {
                _prompt.Text = "Press B";
            } else
            {
                _prompt.Text = "Press Enter";
            }
                
            _prompt.Visible = true;
        }
        else
        {
            _prompt.Text = "Locked";
            _prompt.Visible = true;
        }
    }

    private void EnterLevel()
    {
        if (!_isUnlocked || LevelScene == null)
            return;

        GetTree().ChangeSceneToPacked(LevelScene);
    }
}
