using Godot;
using System;

public partial class Game : Node
{
	[Export]
	public PackedScene PlayerScene { get; set; }
	Player Player;

	int coins = 0;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void OnPlayerCoinGet()
	{
		coins++;
		
	}
}
