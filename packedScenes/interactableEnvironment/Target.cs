using Godot;
using System;

public partial class Target : PressurePlate
{
    
    private Sprite2D _sprite;
    public override void _Ready()
    {
        base._Ready();

        _sprite = GetNode<Sprite2D>("Sprite2D");
    }
    protected override void OnAreaEntered(Area2D area)
    {
        if (area.IsInGroup("BULLET"))
        {
            GD.Print("BLAH BLAH");
            _sprite.Modulate = new Color(0.354f, 1.16f, 1.066f);
        }
        base.OnAreaEntered(area);
    }
   
}
