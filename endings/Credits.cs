using Godot;
using System;

public partial class Credits : Control
{
	public void ReturnToLobbyPressed()
	{
		GD.Print("The Return to Lobby button was pressed.");
		GetTree().ChangeSceneToFile("res://level/Lobby.tscn");
	}
}
