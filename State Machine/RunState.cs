// File: RunState.cs
using Godot;

public partial class RunState : State
{
    public override void Enter()
    {
        Player.PlayerAnim.Play("run_player");
    }

    public override void PhysicsUpdate(double delta)
    {
        if (Input.IsActionJustPressed("attack"))
        {
            StateMachine.TransitionTo("AttackState");
            return;
        }

        Vector2 direction = Input.GetVector("left", "right", "up", "down");
        
        if (direction == Vector2.Zero)
        {
            StateMachine.TransitionTo("IdleState");
        }
        else
        {
            Player.Velocity = direction * Player.Speed;
            Player.HandleFlipLogic(direction);
        }
    }
}