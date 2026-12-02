using Godot;
using System;

public partial class Ui : Panel
{
	[Export] public TextureRect MyTextureRect;
	[Export] public TextureRect MyTextureRect2;
	[Export] public Label MyLabel;
	[Export] public Label MyLabel2;
    [Export] public Label TimerText;

    private bool _showInfo = false;

	public override void _Ready()
	{
		MyLabel.Visible = false;
		MyLabel2.Visible = false;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("inventory"))
		{
			_showInfo = !_showInfo;

			MyLabel.Visible = _showInfo;
			MyLabel2.Visible = _showInfo;
		}
	}

	public void ChangeImage(string imagePath)
	{
		MyTextureRect.Texture = GD.Load<Texture2D>(imagePath);
	}
	public void ChangeImage2(string imagePath)
	{
		MyTextureRect2.Texture = GD.Load<Texture2D>(imagePath);
	}
}

