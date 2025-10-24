using Godot;
using System;
using System.Collections.Generic;

public partial class UpgradeMenu : Node
{
	List<PackedScene> upgradeScenes;
	string[] upgradeNames;
	VBoxContainer VBox;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		VBox = GetNode<VBoxContainer>("CanvasLayer/VBoxContainer");
		upgradeNames = DirContents("res://Upgrades");
		for (int i = 0; i < upgradeNames.Length; i++)
		{
			upgradeScenes.Add(ResourceLoader.Load<PackedScene>($"res://Upgrades/{upgradeNames[i]}"));
			var upgrade = upgradeScenes[i].Instantiate<UpgradeItem>();
			upgrade.Upgrade += Upgraded;
			VBox.AddChild(upgrade);
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}


	public string[] DirContents(string path)
	{
		using var dir = DirAccess.Open(path);
		if (dir != null)
		{
			string[] UpgradeList;
			dir.ListDirBegin();
			UpgradeList = dir.GetFiles();
			return UpgradeList;
		}
		else
		{
			GD.Print("No file found");
			return [];
		}
	}
	public void Upgraded()
	{
	}
}
