using Godot;
using System;

public partial class TrapSpike : StaticBody2D
{
	[Export] public float TimerOffset = 1.5f;

	private Timer _timer;
    private AnimatedSprite2D _animation;
	private bool isTrapActive = false;
	private bool _isSwitching = false;
	private CollisionShape2D _collision;

    [Export] public Node2D Player;
    [Export] public float AudioRange = 300.0f;
    private AudioStreamPlayer2D _spikeTrapSoundEffect;
	private AudioStreamPlayer2D _laserTrapSoundEffect;

	public override async void _Ready()
	{
		_animation = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_timer = GetNode<Timer>("Timer");
		_collision = GetNode<CollisionShape2D>("CollisionShape2D");

        _spikeTrapSoundEffect = GetNode<AudioStreamPlayer2D>("SpikeTrapSoundEffect");
        _laserTrapSoundEffect = GetNode<AudioStreamPlayer2D>("LaserTrapSoundEffect");

		_timer.WaitTime = 3.0;
		_timer.Timeout += OnTimerTimeout;

        Player = GetTree().GetFirstNodeInGroup("player") as Player;

        await ToSignal(GetTree().CreateTimer(TimerOffset), SceneTreeTimer.SignalName.Timeout);
		_timer.Start();
	}

	private void PlayAnimation(string animationName)
    {
        if (_animation.Animation != animationName)
        {
            _animation.Play(animationName);
        }

		float distance = GlobalPosition.DistanceTo(Player.GlobalPosition);

		if (distance <= AudioRange)
		{
			if (!_spikeTrapSoundEffect.Playing)
			{
				_spikeTrapSoundEffect.Play();
			}

			if (!_laserTrapSoundEffect.Playing)
			{
				_laserTrapSoundEffect.Play();
			}

		}
		else
		{
			//_spikeTrapSoundEffect.Stop();
			_laserTrapSoundEffect.Stop();
		}
    }

	public async void OnTimerTimeout()
	{
		GD.Print("Time activates");
		if(_isSwitching)
		{
			return;
		}

		_isSwitching = true;

		if(isTrapActive == false)
		{
			PlayAnimation("transition_off");
			await ToSignal(_animation, AnimatedSprite2D.SignalName.AnimationFinished);

			_collision.SetDeferred("disabled", true);
			PlayAnimation("off");
			await ToSignal(_animation, AnimatedSprite2D.SignalName.AnimationFinished);

			isTrapActive = true;
		}
		else
		{
			PlayAnimation("transition_on");
			await ToSignal(_animation, AnimatedSprite2D.SignalName.AnimationFinished);
			_collision.SetDeferred("disabled", false);


			PlayAnimation("on");
			await ToSignal(_animation, AnimatedSprite2D.SignalName.AnimationFinished);

			isTrapActive = false;
		}

		_isSwitching = false;
	}

	private async void Switch()
    {
        await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);
    }
}
