using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Signal]
	public delegate void CoinGetEventHandler();
	[Signal]
	public delegate void PlayerDeathEventHandler();
	public float Accel = -100.0f;
	public float Limit = -500.0f;
	public const float JumpVelocity = -400.0f;

	AnimationPlayer AnimationPlayer;
	public override void _Ready()
	{
		AnimationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
	}


	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		Velocity = velocity;
		MoveAndSlide();
	}
	// Animation playing function
	public void PlayAnimation(string aName)
	{
		if (AnimationPlayer != null)
		{
			AnimationPlayer.Play(aName);
		}
	}
	// Collision detection function;
	public void OnCollision(Node2D body)
	{
		if (body is Coin)
		{
			EmitSignal(SignalName.CoinGet);
			body.QueueFree();
		}
		else if (body is Laser || body is Rocket)
		{
			EmitSignal(SignalName.PlayerDeath);
		}

	}
}
