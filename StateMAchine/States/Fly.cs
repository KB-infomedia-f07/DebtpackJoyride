using Godot;
using System;

public partial class Fly : State
{
	[Export]
	Player player;
	public override void Enter()
	{
		GD.Print("Entering Fly");
	}

    public override void Exit()
    {
		GD.Print("Exiting Fly");
    }

	public override void PhysicsUpdate(double delta)
	{
		var velocity = player.Velocity;
		var position = player.Position;
		var direction = Input.GetVector("none", "none", "Fly", "none");
		if (direction.Y < 0)
		{
			velocity.Y += player.Accel;
			if (velocity.Y < player.Limit)
			{
				velocity.Y = player.Limit;
			}
			
		}
		// Playing Animations
		if (player.Velocity.Y < 0)
		{
			//player.PlayAnimation("Fly");
		}
		else
		{
			//player.PlayAnimation("Fall");
		}
		player.Position = position;
		player.Velocity = velocity;
		if (player.IsOnFloor() && Math.Abs(player.Velocity.Y) == 0)
		{
			EmitSignal(State.SignalName.Transitioned, this, "Run");
		}
    }

	public override void Update(double delta)
	{
    }

}
