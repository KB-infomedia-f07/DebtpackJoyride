using Godot;
using System;
using Godot.Collections;

public partial class Main : Node
{
	CanvasLayer DeathLayer;
	CanvasLayer UpgradeLayer;
	RichTextLabel hiScoretxt;
	RichTextLabel cointxt;
	RichTextLabel globalCointxt;
	RichTextLabel pointtxt;
	Game Game;

	int globalCoins = 0;
	int hiScore = 0;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Fetching relevant nodes
		DeathLayer = GetNode<CanvasLayer>("Menu/DeathLayer");
		hiScoretxt = GetNode<RichTextLabel>("Menu/DeathLayer/VBoxContainer/HiScore");
		cointxt = GetNode<RichTextLabel>("Menu/DeathLayer/VBoxContainer/Coins");
		pointtxt = GetNode<RichTextLabel>("Menu/DeathLayer/VBoxContainer/Score");
		globalCointxt = GetNode<RichTextLabel>("Menu/DeathLayer/VBoxContainer/GlobalCoins");
		UpgradeLayer = GetNode<CanvasLayer>("Menu/UpgradeLayer");
		Game = GetNode<Game>("Game");

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	// 
	public void OnPlayerDeath()
	{
		// Fetching relevant data from game
		int points = Game.points;
		if (hiScore < points)
		{
			hiScore = points;
		}
		globalCoins += Game.coins;

		// Displaying player stats
		cointxt.Text = $"Coins this run:{Game.coins}";
		globalCointxt.Text = $"Total coins:{globalCoins}";
		hiScoretxt.Text = $"Current High Score:{hiScore}";
		pointtxt.Text = $"Points this run:{points}";

		// Pausing tree and showing game over
		GetTree().Paused = true;
		DeathLayer.Visible = true;

		// Saving data
		Dictionary<string, Variant> data = new()
		{
			{"coins", globalCoins},
			{"hiScore", hiScore}
		};
		GD.Print($"Points: {points} HiScore: {hiScore} Coins: {globalCoins}");
	}
}
