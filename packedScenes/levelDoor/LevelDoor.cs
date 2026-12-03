using Godot;

public partial class LevelDoor : Area2D
{
    [Export] public PressurePlate PressurePlate;
    [Export] public bool final = false;

    private AnimatedSprite2D _animatedSprite;
    private Label _prompt;

    private Player _player;
    private bool _playerNearby = false;
    private bool _plateActivated = false;
    private string desiredAnimation;

    private bool _canUnlock = false;
    private string _currentAnimation = "";

    private AudioStreamPlayer _doorReadySoundEffect;

    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _prompt = GetNode<Label>("Prompt");

        _prompt.Visible = false;

        _player = GetTree().GetFirstNodeInGroup("player") as Player;

        _doorReadySoundEffect = GetNode<AudioStreamPlayer>("DoorReadySoundEffect");

        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;

        // Optional pressure plate
        if (PressurePlate != null)
        {
            PressurePlate.PlateActivated += OnPlateActivated;
        }

        UpdateDoor();
        GD.Print(desiredAnimation);
    }

    public override void _Process(double delta)
    {
        UpdateDoor();

        if (!_playerNearby || !_canUnlock)
            return;

        if (Input.IsActionJustPressed("interact"))
        {
            ReturnToLobby();
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is not Player player)
            return;

        _playerNearby = true;
        GD.Print("Player has key: " + player.hasKey());
        UpdateDoor();
    }

    private void OnBodyExited(Node2D body)
    {
        if (body != _player)
            return;

        _playerNearby = false;

        UpdateDoor();
    }

    private void OnPlateActivated()
    {
        _plateActivated = true;
        UpdateDoor();
    }

    private void UpdateDoor()
    {
        bool hasKey = _player != null && _player.hasKey();

        // A pressure plate is optional.
        bool plateRequirement = PressurePlate == null || _plateActivated;

        _canUnlock = hasKey && plateRequirement;

        if (!_canUnlock)
            desiredAnimation = "locked";
        else if (_playerNearby)
            desiredAnimation = "open";
        else
            desiredAnimation = "unlock";

        // Only switch animation when state changes
        if (_currentAnimation != desiredAnimation)
        {
            _animatedSprite.Play(desiredAnimation);
            _currentAnimation = desiredAnimation;
        }

        UpdatePrompt();
    }

    private void UpdatePrompt()
    {
        if (!_playerNearby)
        {
            _prompt.Visible = false;
            return;
        }

        if (!_canUnlock)
        {
            if (_player == null || !_player.hasKey())
                _prompt.Text = "Requires Keycard";
            else
                _prompt.Text = "Pressure Plate Required";

            _prompt.Visible = true;
        }
        else
        {
            bool hasController = Input.GetConnectedJoypads().Count > 0;
            if (hasController)
            {
                _prompt.Text = "Press B";
            }
            else
            {
                _prompt.Text = "Press Enter";
            }
            _doorReadySoundEffect.Play();
            _prompt.Visible = true;
        }
    }

    private void ReturnToLobby()
    {
        if (!_canUnlock)
            return;

        LevelController level = GetTree().CurrentScene as LevelController;

        if (level != null)
        {
            bool star = _player.hasStar();
            if (!final)
                level.FinishLevel(star);
            else
                level.FinishFinalLevel(star);
        }
    }
}