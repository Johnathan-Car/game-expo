using Godot;
using System;

public partial class Camera : StaticBody2D
{
	[Export] public CharacterBody2D Player;
	[Export] public string CameraMessage = "Default camera message";
	private Sprite2D sprite;
	private Area2D _area;

	// For Text
	private Control _ui;
	private Label _label;

	public override void _Ready()
	{
		_ui = GetNode<Control>("CameraText");
		_label = GetNode<Label>("CameraText/Label");
		
		_label.Text = CameraMessage;
		_ui.Visible = false;

		sprite = GetNode<Sprite2D>("Sprite2D");
		_area = GetNode<Area2D>("Area2D");

		_area.BodyEntered += OnBodyEntered;
		_area.BodyExited += OnBodyExited;
	}

	public override void _Process(double delta)
	{
		LookAtPlayer();
	}
	
	
	private void LookAtPlayer()
	{
		if(Player.GlobalPosition.X < GlobalPosition.X)
		{
			// The player is to the left of the camera
			sprite.FlipH = true;
		}
		else
		{
			// The player is to the right of the camera
			sprite.FlipH = false;
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if(body.IsInGroup("player"))
		{
			GD.Print("Player Entering Detected!");

			_ui.Visible = true;
		}
	}
	private void OnBodyExited(Node2D body)
	{
		if(body.IsInGroup("player"))
		{
			GD.Print("Player Leaving Detected!");

			_ui.Visible = false;
		}
	}
}