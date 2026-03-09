using Godot;
using System;

public partial class SkillEffect : Area2D
{
    [Export] public float Speed = 300.0f; // Tốc độ rơi từ trên trời xuống
    [Export] public int Damage = 10;      // Sát thương
    
    private AnimationPlayer _skillAnim;

    public override void _Ready()
    {
        _skillAnim = GetNode<AnimationPlayer>("AnimationPlayer");
        
        // Chạy hoạt ảnh ngay khi chiêu vừa được tạo ra
        _skillAnim.Play("skill_fall");

        // Lắng nghe va chạm
        BodyEntered += OnBodyEntered;

        // Tự biến mất sau 2 giây nếu không trúng ai (tránh rác game)
        GetTree().CreateTimer(2.0f).Timeout += QueueFree; 
    }

    public override void _PhysicsProcess(double delta)
    {
        // Vector2.Down nghĩa là (0, 1) -> Di chuyển thẳng xuống dưới
        Position += Vector2.Down * Speed * (float)delta;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Enemy enemyTarget)
        {
            enemyTarget.TakeDamage(Damage);
            QueueFree(); // Trúng đích thì biến mất
        }
    }
}