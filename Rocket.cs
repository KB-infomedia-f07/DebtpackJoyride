using Godot;
using System;

public partial class Rocket : StaticBody2D
{
	public float speed = -700;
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
		position.X += (float)(speed * delta);

		Position = position;
	}

}
