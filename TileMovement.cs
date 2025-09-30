using Godot;
using System;

public partial class TileMovement : Node2D
{
	public double speed = -300;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		var position = Position;
		position.X += (float)(speed * delta);
		Position = position;

	}

	public void OnTileScreenExited()
	{
		GD.Print("s");
		QueueFree();
	}
}
