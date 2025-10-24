using Godot;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

public partial class Game : Node
{
	// Variables
	[Signal]
	public delegate void DieEventHandler();
	[Export]
	public PackedScene RocketScene { get; set; }
	Player Player;
	RichTextLabel Coin;
	RichTextLabel Score;
	Timer TileSpawnTimer;
	Marker2D SpawnPoint;
	Marker2D SpawnPoint2;
	string[] GameTileNames;
	List<PackedScene> GameTileScenes;
	public int coins = 0;
	public int points = 0;
	float speed = -400;
	double runTime = 0;
	CanvasLayer DeathLayer;
	CanvasLayer UpgradeLayer;
	RichTextLabel hiScoretxt;
	RichTextLabel cointxt;
	RichTextLabel globalCointxt;
	RichTextLabel pointtxt;

	public bool gameOver = false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameTileScenes = new();
		// Fetching all relevant nodes
		Coin = GetNode<RichTextLabel>("StatContainer/CoinContainer/CoinsLabel");
		Score = GetNode<RichTextLabel>("StatContainer/ScoreContainer/ScoreLabel");
		TileSpawnTimer = GetNode<Timer>("TileSpawnTimer");
		SpawnPoint = GetNode<Marker2D>("SpawnPoint");
		SpawnPoint2 = GetNode<Marker2D>("SpawnPoint2");
		GameTileNames = DirContents("res://GameTiles");
		// Fetching all Game-Tiles
		for (int i = 0; i < GameTileNames.Length; i++)
		{
			GameTileScenes.Add(ResourceLoader.Load<PackedScene>($"res://GameTiles/{GameTileNames[i]}"));
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		runTime += delta;
		speed = (float)(-400 - Math.Pow(runTime, 0.936)*2);
		// Counters
		Coin.Text = $"{coins}";
		Score.Text = $"{points}";
		if (gameOver)
		{
			GetTree().Paused = true;
		}
	}

	// Coin Counting function
	public void OnPlayerCoinGet()
	{
		coins++;

	}

	public void OnPlayerDeath()
	{
		gameOver = true;
		EmitSignal(SignalName.Die);
	}

	public void OnPointsTimer()
	{
		points++;
	}

	// Tile Spawning Function
	public void OnTileSpawnerReady()
	{
		GD.Print(speed);
		// Randomising which tile is spawned
		Random rand = new Random();
		var position = SpawnPoint.Position;
		var GameTile = GameTileScenes[rand.Next(0, GameTileNames.Length)].Instantiate<TileMovement>();
		GameTile.Position = position;
		GameTile.speed = speed;
		AddChild(GameTile);
	}
	public void OnRocketSpawnReady()
	{
		// Randomising where and when rocket is spawned
		Random rand = new Random();
		var posRandom = rand.Next(0, 6);
		if (posRandom % 2 != 0)
		{
			// Finding anchor positions
			var position1 = SpawnPoint.Position;
			var position2 = SpawnPoint2.Position;
			var positionBetween = position1;
			// Dividing distance between anchors
			var dist = (position1.Y - position2.Y) / 6;
			var Rocket = RocketScene.Instantiate<Rocket>();
			// Finding spawning position
			positionBetween.Y = -(position1.Y + dist * posRandom);
			positionBetween.X -= 100;
			Rocket.speedSet = speed - 300;
			Rocket.Position = positionBetween;
			AddChild(Rocket);
		}
	}

	// Folder Checking Function
	public string[] DirContents(string path)
	{
		using var dir = DirAccess.Open(path);
		if (dir != null)
		{
			string[] TileList;
			dir.ListDirBegin();
			TileList = dir.GetFiles();
			return TileList;
		}
		else
		{
			GD.Print("No file found");
			return [];
		}
	}
}
