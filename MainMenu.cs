using Godot;
using System;
using Godot.Collections;

public partial class MainMenu : Node
{
	[Signal]
	public delegate void PlayEventHandler();
	[Signal]
	public delegate void QuitEventHandler();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	// Loading game
	public void OnPlayPressed()
	{
		EmitSignal(SignalName.Play);
	}
	// Exiting
	public void OnQuitPressed()
	{
		GetTree().Quit();
	}
	// resetting data
	public void OnResetPressed()
	{
		Dictionary<string, Variant> data = new()
		{
			{"coins", 0},
			{"hiScore", 0}
		};
		using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Write);
		saveFile.StoreLine(Json.Stringify(data));

	}
}
