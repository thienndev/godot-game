// File: Player.cs
using Godot;
using System;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200.0f; 

    // Chuyển thành public hoặc cung cấp Getter để các State truy cập
    public AnimationPlayer PlayerAnim { get; private set; }
    public Marker2D WeaponSlot { get; private set; }
    public Sprite2D Sprite { get; private set; } 

    private float _defaultWeaponSlotX;
    private StateMachine _stateMachine;

    public override void _Ready()
    {
        PlayerAnim = GetNode<AnimationPlayer>("PlayerAnim");
        WeaponSlot = GetNode<Marker2D>("WeaponSlot");
        Sprite = GetNode<Sprite2D>("PlayerSprite"); 
        _stateMachine = GetNode<StateMachine>("StateMachine");
        
        _defaultWeaponSlotX = WeaponSlot.Position.X;

        // Khởi động State Machine
        _stateMachine.Initialize(this);
    }

    public override void _Process(double delta)
    {
        _stateMachine.Update(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        _stateMachine.PhysicsUpdate(delta);
        MoveAndSlide(); // Di chuyển luôn được xử lý ở đây
    }

    // Tách riêng logic lật hình ảnh để dùng chung
    public void HandleFlipLogic(Vector2 direction)
    {
        if (direction.X != 0)
        {
            bool isMovingLeft = direction.X < 0;
            Sprite.FlipH = isMovingLeft;

            float slotScaleX = isMovingLeft ? -1.0f : 1.0f;
            WeaponSlot.Scale = new Vector2(slotScaleX, 1);

            float newSlotX = isMovingLeft ? -_defaultWeaponSlotX : _defaultWeaponSlotX;
            WeaponSlot.Position = new Vector2(newSlotX, WeaponSlot.Position.Y);
        }
    }

    // Giữ nguyên hàm này vì AnimationPlayer sẽ gọi trực tiếp vào đây
    public void TriggerWeapon()
    {
        GD.Print("--- TRẠM 1: PlayerAnim đã gọi thành công hàm TriggerWeapon!");
        if (WeaponSlot.GetChildCount() > 0)
        {
            Node childNode = WeaponSlot.GetChild(0);
            if (childNode is Weapon currentWeapon)
            {
                currentWeapon.PlayAttackAnimation();
            }
            else
            {
                GD.PrintErr("LỖI TRẠM 3: Đồ vật này KHÔNG có chứa script Weapon.cs!");
            }
        }
        else
        {
            GD.PrintErr("LỖI TRẠM 2: Bàn tay (WeaponSlot) đang trống không, không cầm gì cả!");
        }
    }
}