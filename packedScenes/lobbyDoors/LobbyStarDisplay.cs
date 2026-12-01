using Godot;
using System;

public partial class LobbyStarDisplay : Control
{
	// Called when the node enters the scene tree for the first time.
	private TextureRect _star_complete;
    private TextureRect _star_collected;
    private TextureRect _star_speed;
    private Label _level_label;
	private LobbyDoor _door;
	private int _level;
    private string starImage = "res://GameExpo Files/Assets/Items/Star.png";
    public override void _Ready()
	{
		_star_complete = GetNode<TextureRect>("NinePatchRect/Star_complete");
        _star_collected = GetNode<TextureRect>("NinePatchRect/Star_collected");
        _star_speed = GetNode<TextureRect>("NinePatchRect/Star_speed");
        _level_label = GetNode<Label>("NinePatchRect/LevelLabel");
        _door = GetParent<LobbyDoor>();
		_level = _door.DoorLevelId;

        _level_label.Text = "Level " + _level;

        UpdateStars();
    }

    public void UpdateStars()
    {
        if (!GameManager.Levels.ContainsKey(_level))
            return;

        GameManager.LevelProgress progress = GameManager.Levels[_level];

        if (progress.Completed) {
            _star_complete.Texture = GD.Load<Texture2D>(starImage);
        }

        if (progress.CollectStar)
        {
            _star_collected.Texture = GD.Load<Texture2D>(starImage);
        }

        if (progress.TimeStar)
        {
            _star_speed.Texture = GD.Load<Texture2D>(starImage); 
        }
    }


}
