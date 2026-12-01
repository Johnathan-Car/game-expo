using Godot;
using System;

public partial class GoodEnding : Node2D
{
	[Export] public Label MyLabel;
	[Export] public Label MyLabel2;
	[Export] public Player MyPlayer;
	[Export] public DeathFadeOut Fade;

	private GameManager _functions = new GameManager();

	public override void _Ready()
	{
		MyLabel.Visible = false;
		MyLabel2.Visible = false;
		MyPlayer.IsStationary = true;
		PlayTextSequence();
	}

	private async void PlayTextSequence()
	{
		// Wait for the first 2 seconds
		MyPlayer.Visible = true;
		await ToSignal(GetTree().CreateTimer(2.0), SceneTreeTimer.SignalName.Timeout);

		// Now first message
		MyLabel.Text = "Let's see, how well did you performed little Bot.";
		MyLabel.Visible = true;
		
		
		await ToSignal(GetTree().CreateTimer(4.0), SceneTreeTimer.SignalName.Timeout);

		MyLabel.Text = "You have earned...";
		await ToSignal(GetTree().CreateTimer(2.0), SceneTreeTimer.SignalName.Timeout);


		MyLabel2.Text = GameManager.GetTotalStars().ToString();
		MyLabel2.Text += " stars.";
		MyLabel2.Visible = true;

		await ToSignal(GetTree().CreateTimer(4.0), SceneTreeTimer.SignalName.Timeout);
		MyLabel.Visible = false;
		MyLabel2.Visible = false;

		await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);
		
		MyLabel.Text = "...";	
		MyLabel.Visible = true;

		await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
		MyLabel.Text = "I am impressed little Bot...";

		// Wait for three seconds
		await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
		
		// Display next message
		MyLabel.Text = "You have performed well, even better than the others.";	

		await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
		MyLabel.Text = "Perhaps its time to go see the surface.";
		
		await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
		MyLabel.Text = "It has been reduced to a wasteland...";
		
		await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
		MyLabel.Text = "and yet I feel as though you are ready.";
		
		await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
		MyLabel.Text = "I wish you the best of luck out there...";
		MyPlayer.Visible = false;

		await ToSignal(GetTree().CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);
		MyLabel.Text = "My Good Bot...";
		
		await ToSignal(GetTree().CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);
		MyLabel.Visible = false;

		Fade.FadeToColor(Colors.White);
		await ToSignal(GetTree().CreateTimer(2.0), SceneTreeTimer.SignalName.Timeout);
	
		GetTree().ChangeSceneToFile("res://endings/credits.tscn");
	}
}
