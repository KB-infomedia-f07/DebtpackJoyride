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
	Button pauseBtn;

	int globalCoins = 0;
	int hiScore = 0;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Fetching menu nodes
		DeathLayer = GetNode<CanvasLayer>("Menu/DeathLayer");
		hiScoretxt = GetNode<RichTextLabel>("Menu/DeathLayer/BoxContainer/VBoxContainer/HiScore");
		cointxt = GetNode<RichTextLabel>("Menu/DeathLayer/BoxContainer/VBoxContainer/Coins");
		pointtxt = GetNode<RichTextLabel>("Menu/DeathLayer/BoxContainer/VBoxContainer/Score");
		globalCointxt = GetNode<RichTextLabel>("Menu/DeathLayer/BoxContainer/VBoxContainer/GlobalCoins");
		UpgradeLayer = GetNode<CanvasLayer>("Menu/UpgradeLayer");
		Game = GetNode<Game>("Game");
		pauseBtn = GetNode<Button>("PauseBtn");
		Game.Die += Die;
		ReturnToGame();

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void Die()
	{
		// Fetching relevant data from game
		int points = Game.points;
		if (hiScore < points)
		{
			hiScore = points;
		}
		globalCoins += Game.coins;

		// Displaying player stats
		cointxt.Text = $"Coins this run: {Game.coins}";
		globalCointxt.Text = $"Total coins: {globalCoins}";
		hiScoretxt.Text = $"Current High Score: {hiScore}";
		pointtxt.Text = $"Points this run: {points}";

		// Pausing tree and showing game over
		GetTree().Paused = true;
		DeathLayer.Visible = true;
		pauseBtn.Disabled = true;

		// Saving data
		Dictionary<string, Variant> data = new()
		{
			{"coins", globalCoins},
			{"hiScore", hiScore}
		};
		using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Write);
		saveFile.StoreLine(Json.Stringify(data));

	}
	public void OnRetry()
	{
		GetTree().Paused = false;
		GetTree().CallDeferred("reload_current_scene");
	}

	public void ReturnToGame()
	{
		using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Read);
		var json = new Json();
		while (saveFile.GetPosition() < saveFile.GetLength())
		{
			var line = json.Parse(saveFile.GetLine());
			var nodeData = new Dictionary<string, Variant>((Dictionary)json.Data);
			GD.Print(nodeData);
			hiScore = (int)nodeData["hiScore"];
			globalCoins = (int)nodeData["coins"];
		}
	}

	public void OnPausePressed()
	{
		if (GetTree().Paused == false)
		{
			GetTree().Paused = true;
		}
		else
		{
			GetTree().Paused = false;
		}
		GD.Print(333);
	}
	
}
