using Godot;
using System;

public partial class Run : State
{
	[Export]
	Player player;
	public override void Enter()
	{
		GD.Print("Entering run");
		//player.PlayAnimation("Run");
    }

    public override void Exit()
    {
		GD.Print("Exiting run");
    }

	public override void PhysicsUpdate(double delta)
	{
		if (Input.IsActionJustPressed("Fly"))
		{
			EmitSignal(State.SignalName.Transitioned, this, "Fly");
		}
    }


	public override void Update(double delta)
	{
		if (Input.IsActionJustPressed("Fly"))
		{
			EmitSignal(State.SignalName.Transitioned, this, "Fly");
		}
    }

}
