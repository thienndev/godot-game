// File: IdleState.cs
using Godot;

public partial class IdleState : State
{
    public override void Enter()
    {
        Player.PlayerAnim.Play("idle_player");
        Player.Velocity = Vector2.Zero;
    }

    public override void PhysicsUpdate(double delta)
    {
        if (Input.IsActionJustPressed("attack"))
        {
            StateMachine.TransitionTo("AttackState");
            return;
        }

        Vector2 direction = Input.GetVector("left", "right", "up", "down");
        if (direction != Vector2.Zero)
        {
            StateMachine.TransitionTo("RunState");
        }
    }
}