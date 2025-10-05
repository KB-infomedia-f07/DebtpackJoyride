using Godot;
using System;

public partial class Main : Node
{
	CanvasLayer DeathLayer;
	CanvasLayer UpgradeLayer;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		DeathLayer = GetNode<CanvasLayer>("Menu/DeathLayer");
		UpgradeLayer = GetNode<CanvasLayer>("Menu/UpgradeLayer");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnPlayerDeath()
	{
		GetTree().Paused = true;
		//DeathLayer.Visible = true;
	}
}
