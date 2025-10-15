using Godot;
using System;

public partial class Rocket : StaticBody2D
{
	public float AccelY = 0;
	public float speedY = 0;
	public float speedX = -400;
	public float limitY = 300;
	Random rand = new();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		var position = Position;

		// Movement in X-axis
		position.X += (float)(speedX * delta);
		// Movement in Y-axis
		speedY += (float)(AccelY * delta);
		if (speedY > limitY)
		{
			speedY = limitY;
		}
		else if (speedY < -limitY)
		{
			speedY = -limitY;
		}
		position.Y += (float)(speedY * delta);

		Position = position;
	}

	public void OnAccelChange()
	{
		AccelY = 250 - rand.Next(0, 501);
	}
}
