using Godot;
using System;

public partial class PressureDoor : StaticBody2D
{
	[Export] public PressurePlate _pressurePlate;
	[Export] public bool IsOpen = false;
	private AnimatedSprite2D _sprite;
	private CollisionShape2D _collision;
	public override void _Ready()
	{
		_collision = GetNode<CollisionShape2D>("CollisionShape2D");
		_sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_pressurePlate.PlateActivated += OpenDoor;
		_pressurePlate.PlateDeactivated += CloseDoor;

		if (IsOpen)
		{
			OpenDoor();
		}
	}
	public void OpenDoor()
	{
		GD.Print("Door Opening!");
		if (_sprite.Animation != "open")
			_sprite.Play("open");
		_collision.SetDeferred("disabled", true);
	}

	public void CloseDoor()
	{
		GD.Print("Door Closing!");
        if (_sprite.Animation != "default")
            _sprite.Play("default");
        _collision.SetDeferred("disabled", false);
	}
}
