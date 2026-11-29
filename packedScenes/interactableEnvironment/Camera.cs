using Godot;
using System;

public partial class Camera : StaticBody2D
{
	[Export] public CharacterBody2D Player;

	private Sprite2D sprite;

	public override void _Ready()
	{
		sprite = GetNode<Sprite2D>("Sprite2D");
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
}
