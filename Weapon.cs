using Godot;
using System;

public partial class Weapon : Node2D 
{
    [Export] public PackedScene SkillScene; 
    private AnimationPlayer _weaponAnim;

    public override void _Ready()
    {
        _weaponAnim = GetNode<AnimationPlayer>("WeaponAnim"); 
        _weaponAnim.AnimationFinished += OnAnimationFinished;
        _weaponAnim.Play("idle"); 
    }

    public void PlayAttackAnimation()
    {
        _weaponAnim.Play("attack"); 
        
        // GỌI HÀM THẢ CHIÊU TỪ TRÊN TRỜI XUỐNG
        CastSkillFromSky();
    }

    // --- LOGIC MỚI: TÌM QUÁI VÀ THẢ CHIÊU ---
private void CastSkillFromSky()
    {
        if (SkillScene == null) return;

        // --- 1. PHƯƠNG ÁN B: ĐÁNH CHAY (Sửa lỗi ngược hướng) ---
        // Lấy tỷ lệ Scale.X của WeaponSlot (Node cha của vũ khí) để biết hướng chuẩn xác 100%
        float facingDirection = 1.0f;
        if (GetParent() is Node2D weaponSlot)
        {
            facingDirection = Mathf.Sign(weaponSlot.Scale.X);
        }
        
        // Mặc định: Rơi cách mặt nhân vật 100 pixel
        Vector2 targetGroundPosition = GlobalPosition + new Vector2(facingDirection * 100, 0);

        // --- 2. PHƯƠNG ÁN A: TÌM QUÁI VẬT GẦN NHẤT ---
        var enemies = GetTree().GetNodesInGroup("Enemies");
        Node2D closestEnemy = null;
        
        // GIỚI HẠN TẦM ĐÁNH: Chỉ khóa mục tiêu quái vật trong vòng 600 pixel
        float shortestDistance = 1600.0f; 

        // Duyệt qua tất cả quái vật trên bản đồ
        foreach (Node node in enemies)
        {
            // Ép kiểu an toàn để đảm bảo không bị lỗi vặt
            if (node is Node2D enemy) 
            {
                float distance = GlobalPosition.DistanceTo(enemy.GlobalPosition);
                if (distance < shortestDistance)
                {
                    shortestDistance = distance;
                    closestEnemy = enemy;
                }
            }
        }

        // --- 3. QUYẾT ĐỊNH TỌA ĐỘ RƠI ---
        if (closestEnemy != null)
        {
            targetGroundPosition = closestEnemy.GlobalPosition;
            GD.Print($"[RADAR] Đã khóa mục tiêu: {closestEnemy.Name} (cách {Mathf.RoundToInt(shortestDistance)}px)");
        }
        else
        {
            GD.Print("[RADAR] Không có quái trong tầm ngắm, xuất chiêu đánh chay!");
        }

        // --- 4. GỌI CHIÊU THỨC ---
        SkillEffect skill = SkillScene.Instantiate<SkillEffect>();
        GetTree().CurrentScene.AddChild(skill);

        // Đặt chiêu rơi từ trên trời (cách mặt đất 250px)
        skill.GlobalPosition = targetGroundPosition + new Vector2(0, -250);
    }

    private void OnAnimationFinished(StringName animName)
    {
        if (animName == "attack") 
        {
            _weaponAnim.Play("idle"); 
        }
    }
}