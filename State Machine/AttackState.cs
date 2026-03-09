using Godot;

public partial class AttackState : State
{
    public override void Enter()
    {
        GD.Print("BẮT ĐẦU CHƯỞNG!");
        Player.PlayerAnim.Play("attack_player");
        
        // Đăng ký sự kiện khi hoạt ảnh kết thúc
        Player.PlayerAnim.AnimationFinished += OnAnimationFinished;

        // SỬA LỖI TRƯỢT: Ép nhân vật đứng im ngay khi bắt đầu vung vũ khí
        Player.Velocity = Vector2.Zero; 
    }

    public override void PhysicsUpdate(double delta)
    {
        Vector2 direction = Input.GetVector("left", "right", "up", "down");

        // CƠ CHẾ HIT AND RUN (Animation Canceling)
        // Nếu người chơi bấm phím di chuyển trong khi đang chém
        if (direction != Vector2.Zero)
        {
            // Hủy luôn trạng thái tấn công và chuyển sang trạng thái chạy
            StateMachine.TransitionTo("RunState");
        }
    }

    public override void Exit()
    {
        // Hủy đăng ký sự kiện để dọn dẹp bộ nhớ
        Player.PlayerAnim.AnimationFinished -= OnAnimationFinished;
    }

    private void OnAnimationFinished(StringName animName)
    {
        if (animName == "attack_player")
        {
            // Đánh xong thì quay về trạng thái đứng im (nếu không bấm gì cả)
            StateMachine.TransitionTo("IdleState");
        }
    }
}