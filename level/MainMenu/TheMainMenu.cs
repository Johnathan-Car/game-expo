using Godot;
using System;

public partial class TheMainMenu : Control
{
	private Panel MainMenuScreen;
	private Panel SettingsMenuScreen;


	public override void _Ready()
	{
		base._Ready();
		MainMenuScreen = GetNode<Panel>("MainMenuScreen");
		SettingsMenuScreen = GetNode<Panel>("SettingsMenuScreen");

		MainMenuScreen.Show();
		SettingsMenuScreen.Hide();
	}

	public void StartButtonPressed()
	{
		GD.Print("The Start button was pressed.");
		GetTree().ChangeSceneToFile("res://level/Lobby.tscn");
	}

	public void SettingsButtonPressed()
	{
		GD.Print("The Settings button was pressed.");
		MainMenuScreen.Hide();
		SettingsMenuScreen.Show();
	}

	public void ReturnButtonPressed()
	{
		GD.Print("The Return button was pressed.");
		MainMenuScreen.Show();
		SettingsMenuScreen.Hide();
	}

	public void AudioOnButtonPressed()
	{
		GD.Print("The Audio On button was pressed.");
		AudioServer.SetBusMute(AudioServer.GetBusIndex("Master"), false);
	}
	public void AudioOffButtonPressed()
	{
		GD.Print("The Audio Off button was pressed.");
		AudioServer.SetBusMute(AudioServer.GetBusIndex("Master"), true);
	}

}
