using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
    [Export] public int MaxHealth = 30;
    // THÊM MỚI: Tốc độ chạy của quái vật
    [Export] public float Speed = 100.0f; 
    
    private int _currentHealth;
    private AnimationPlayer _enemyAnim;
    
    // THÊM MỚI: Biến để lật mặt quái vật khi đuổi theo
    private Sprite2D _sprite; 
    
    // THÊM MỚI: Biến lưu trữ mục tiêu (người chơi)
    private Player _target;

    public override void _Ready()
    {
        _currentHealth = MaxHealth;
        _enemyAnim = GetNode<AnimationPlayer>("AnimationPlayer");
        _sprite = GetNode<Sprite2D>("Sprite2D"); // Đảm bảo tên Node trùng khớp trên Cây Node của bạn
        
        _enemyAnim.Play("idle_enemy");
        _enemyAnim.AnimationFinished += OnAnimationFinished;

        // THÊM MỚI: Bật "Radar" lắng nghe sự kiện khi có vật chạm vào vùng nhìn thấy
        Area2D detectionArea = GetNode<Area2D>("DetectionArea");
        detectionArea.BodyEntered += OnBodyEntered;
        detectionArea.BodyExited += OnBodyExited; // Khi người chơi chạy thoát
    }

    // THÊM MỚI: Hàm xử lý di chuyển liên tục mỗi khung hình
    public override void _PhysicsProcess(double delta)
    {
        // Nếu có mục tiêu và quái vẫn còn sống
        if (_target != null && _currentHealth > 0)
        {
            // Tính toán hướng đi: Điểm đến (Player) trừ đi Điểm xuất phát (Enemy)
            Vector2 direction = (_target.GlobalPosition - GlobalPosition).Normalized();
            
            // Cài đặt vận tốc
            Velocity = direction * Speed;
            
            // Lật mặt quái vật hướng về phía người chơi
            _sprite.FlipH = direction.X < 0; 
            
            // Lệnh bắt buộc để quái vật thực sự bước đi
            MoveAndSlide();
        }
    }

    // THÊM MỚI: Sự kiện khi có vật thể bước vào vùng nhìn thấy
    private void OnBodyEntered(Node2D body)
    {
        // Kiểm tra xem vật thể đó có phải là Player không?
        if (body is Player playerNode)
        {
            _target = playerNode; // Khóa mục tiêu!
            GD.Print("Quái vật: Phát hiện mục tiêu, xông lên!!");
        }
    }

    // THÊM MỚI: Sự kiện khi vật thể thoát khỏi vùng nhìn thấy
    private void OnBodyExited(Node2D body)
    {
        if (body is Player)
        {
            _target = null; // Mất dấu, quên mục tiêu đi
            Velocity = Vector2.Zero; // Dừng lại không chạy nữa
            GD.Print("Quái vật: Kẻ địch đi quá xa, quay về trạng thái nghỉ...");
        }
    }

    // ----------------------------------------------------
    // CÁC HÀM CŨ Ở DƯỚI ĐÂY GIỮ NGUYÊN KHÔNG THAY ĐỔI
    // ----------------------------------------------------
    public void TakeDamage(int damageAmount)
    {
        _currentHealth -= damageAmount;
        GD.Print($"Quái bị đánh trúng! Máu còn: {_currentHealth}");
        _enemyAnim.Play("hit_enemy");
        if (_currentHealth <= 0) Die();
    }

    private void OnAnimationFinished(StringName animName)
    {
        if (animName == "hit_enemy" && _currentHealth > 0)
        {
            _enemyAnim.Play("idle_enemy");
        }
    }

    private void Die()
    {
        GD.Print("Quái vật đã bị tiêu diệt!");
        QueueFree(); 
    }
}