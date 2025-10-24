using Godot;
using System;

public partial class Rocket : StaticBody2D
{
	public float speed = -0;
	public float speedSet = -0;
	Random rand = new();
	AnimationPlayer animationPlayer;
	CollisionShape2D collisionShape2D;
	Sprite2D rocketSprite;
	Sprite2D dangerSprite;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		collisionShape2D = GetNode<CollisionShape2D>("CollisionShape2D");
		rocketSprite = GetNode<Sprite2D>("Rocket");
		dangerSprite = GetNode<Sprite2D>("Danger");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		var position = Position;

		position.X += (float)(speed * delta);

		Position = position;
	}

	public void OnRocketStart()
	{
		rocketSprite.Visible = true;
		dangerSprite.Visible = false;
		collisionShape2D.Disabled = false;
		var position = Position;
		position.X += 400;
		Position = position;
		speed = speedSet;
	}
	public void OnRocketExited()
	{
		GD.Print("ss");
		QueueFree();
	}

}
