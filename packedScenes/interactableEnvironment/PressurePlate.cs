using Godot;
using System;

public partial class PressurePlate : StaticBody2D
{
	[Signal]	
	public delegate void PlateActivatedEventHandler();
	[Signal]	
	public delegate void PlateDeactivatedEventHandler();

	private Area2D _area;

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Ready()
	{
		_area = GetNode<Area2D>("Area2D");

		_area.AreaEntered += OnAreaEntered;
		_area.BodyExited += OnBodyExited;
	}

    protected virtual void OnAreaEntered(Area2D area)
    {
        if (area.IsInGroup("BULLET"))
        {
            GD.Print("Target activated!");
            EmitSignal(SignalName.PlateActivated);
        }
    }

    private void OnBodyExited(Node2D body)
	{
		if(body.IsInGroup("player"))
		{
			GD.Print("Pressure plate deactivated!");

			EmitSignal(SignalName.PlateDeactivated);
		}
	}
}
