using Godot;
using System;

public partial class Credits : Control
{
	[Export] public Label MyLabel;
	private GameManager _functions = new GameManager();

	public override void _Ready()
	{
		if(GameManager.GetTotalStars() >= 15)
		{
			MyLabel.Text = "Congratulations! You are truly the Greatest Bot!";
		}
	}

	public void ReturnToLobbyPressed()
	{
		GD.Print("The Return to Lobby button was pressed.");
		GetTree().ChangeSceneToFile("res://level/Lobby.tscn");
	}
}
