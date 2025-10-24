using Godot;
using System;
using Godot.Collections;

public partial class Main : Node
{
	//Imported scenes
	[Export]
	public PackedScene GameScene { get; set; }
	[Export]
	public PackedScene UpgradeScene { get; set; }
	CanvasLayer DeathLayer;
	RichTextLabel hiScoretxt;
	RichTextLabel cointxt;
	RichTextLabel globalCointxt;
	RichTextLabel pointtxt;
	Game Game;
	MainMenu mainMenu;
	Button pauseBtn;
	CanvasLayer pauseLayer;
	bool gameRunning = false;
	// global variables
	public int globalCoins = 0;
	public int hiScore = 0;
	// Upgrades
	public static bool doubleCoins = false;
	public static bool doublePoints = false;
	bool[] upgradeArr = [doubleCoins, doublePoints];
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Fetching relevant nodes
		DeathLayer = GetNode<CanvasLayer>("Menu/DeathLayer");
		hiScoretxt = GetNode<RichTextLabel>("Menu/DeathLayer/BoxContainer/VBoxContainer/HiScore");
		cointxt = GetNode<RichTextLabel>("Menu/DeathLayer/BoxContainer/VBoxContainer/Coins");
		pointtxt = GetNode<RichTextLabel>("Menu/DeathLayer/BoxContainer/VBoxContainer/Score");
		globalCointxt = GetNode<RichTextLabel>("Menu/DeathLayer/BoxContainer/VBoxContainer/GlobalCoins");
		mainMenu = GetNode<MainMenu>("MainMenu");
		pauseBtn = GetNode<Button>("PauseBtn");
		pauseLayer = GetNode<CanvasLayer>("PauseLayer");
		GetTree().Paused = false;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// Listening for shortcut inputs
		if (Input.IsActionJustPressed("Pause") && gameRunning)
		{
			OnPausePressed();
		}
		if (Input.IsActionJustPressed("Restart") && gameRunning)
		{
			OnRetry();
		}
	}
	// Gamover function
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
	// Reloading function
	public void OnRetry()
	{
		// Deleting and re-adding Game Node
		OnMainMenuPressed();
		OnPlay();
	}
	// Game quitting function
	public void OnQuit()
	{
		GetTree().Quit();
	}

	// Data loading function
	public void ReturnToGame()
	{
		using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Read);
		var json = new Json();
		while (saveFile.GetPosition() < saveFile.GetLength())
		{
			var line = json.Parse(saveFile.GetLine());
			var nodeData = new Dictionary<string, Variant>((Dictionary)json.Data);
			hiScore = (int)nodeData["hiScore"];
			globalCoins = (int)nodeData["coins"];
		}
	}
	// Game pausing function
	public void OnPausePressed()
	{
		if (GetTree().Paused == false)
		{
			GetTree().Paused = true;
			pauseLayer.Visible = true;
		}
		else
		{
			GetTree().Paused = false;
			pauseLayer.Visible = false;
		}
	}
	public void OnPlay()
	{
		gameRunning = true;
		var game = GameScene.Instantiate<Game>();
		Game = game;
		Game.Die += Die;
		mainMenu.GetChild<CanvasLayer>(0).Visible = false;
		GetTree().Paused = false;
		AddChild(game);
		ReturnToGame();
	}
	// Loading main menu
	public void OnMainMenuPressed()
	{
		gameRunning = false;
		Game.QueueFree();
		mainMenu.GetChild<CanvasLayer>(0).Visible = true;
		DeathLayer.Visible = false;

	}
	public void OnUpgrade()
	{
		gameRunning = false;
		mainMenu.GetChild<CanvasLayer>(0).Visible = false;
		Game.QueueFree();
		var UpgradeMenu = UpgradeScene.Instantiate<UpgradeMenu>();
		AddChild(UpgradeMenu);
	}
	
}
