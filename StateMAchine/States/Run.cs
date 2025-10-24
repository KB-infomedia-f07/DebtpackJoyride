using Godot;
using System;

public partial class Run : State
{
	[Export]
	Player player;
	public override void Enter()
	{
    }

    public override void Exit()
    {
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
