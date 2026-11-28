using Godot;
using System;

public partial class PressureDoor : StaticBody2D
{
	[Export] public PressurePlate _pressurePlate;
	[Export] public bool IsOpen = false;
	private CollisionShape2D _collision;
	public override void _Ready()
	{
		_collision = GetNode<CollisionShape2D>("CollisionShape2D");
		_pressurePlate.PlateActivated += OpenDoor;
		_pressurePlate.PlateDeactivated += CloseDoor;

		_collision.SetDeferred("disabled", IsOpen);
	}
	public void OpenDoor()
	{
		GD.Print("Door Opening!");
		_collision.SetDeferred("disabled", true);
	}

	public void CloseDoor()
	{
		GD.Print("Door Closing!");
		_collision.SetDeferred("disabled", false);
	}
}
