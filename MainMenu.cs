using Godot;
using System;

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

	public void OnPlayPressed()
	{
		EmitSignal(SignalName.Play);
	}

	public void OnQuitPressed()
	{
		EmitSignal(SignalName.Quit);
	}
}
