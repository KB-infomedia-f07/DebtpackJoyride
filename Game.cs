using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

public partial class Game : Node
{
	// Variables
	[Signal]
	public delegate void DieEventHandler();
	[Export]
	public PackedScene PlayerScene { get; set; }
	[Export]
	public PackedScene GameTile1Scene { get; set; }
	[Export]
	public PackedScene GameTile2Scene { get; set; }
	Player Player;
	RichTextLabel Coin;
	RichTextLabel Score;
	Timer TileSpawnTimer;
	Marker2D SceneSpawn;
	string[] GameTileNames;
	List<PackedScene> GameTileScenes;
	public int coins = 0;
	public int points = 0;
	float speed = -400;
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
		SceneSpawn = GetNode<Marker2D>("SceneSpawn");
		GameTileNames = DirContents("res://GameTiles");
		// Fetching all Game-Tiles
		for (int i = 0; i < GameTileNames.Length; i++)
		{
			GameTileScenes.Add(ResourceLoader.Load<PackedScene>($"res://GameTiles/{GameTileNames[i]}"));
		}
		GD.Print(GameTileScenes.Count);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// Coin Counter
		Coin.Text = $"{coins}";
		Score.Text = $"{points}";
		// Points Counter
		//GD.Print(points);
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
		// Randomising which tile is spawned
		Random rand = new Random();
		var position = SceneSpawn.Position;
		GD.Print(rand.Next(1, GameTileNames.Length));
		GD.Print(GameTileNames.Length);
		var GameTile = GameTileScenes[rand.Next(0, GameTileNames.Length)].Instantiate<TileMovement>();
		GameTile.Position = position;
		GameTile.speed = speed;
		AddChild(GameTile);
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
