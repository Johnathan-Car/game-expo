using Godot;
using System;

public partial class BadEnding : Node2D
{
	[Export] public Label MyLabel;
	[Export] public Label MyLabel2;
	[Export] public Player MyPlayer;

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
		MyLabel.Text = "That is disappointing little bot...";

		// Wait for three seconds
		await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
		
		// Display next message
		MyLabel.Text = "I guess your aren't a Good Bot after all... are you?";	
		MyPlayer.PlayDeathAnimation();

		await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
		MyLabel.Text = "Perhaps the next one will be more promising.";
		await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);
		MyPlayer.Visible = false;
		
		await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
		MyLabel.Visible = false;
		await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
	
		GetTree().ChangeSceneToFile("res://endings/credits.tscn");
	}
}
