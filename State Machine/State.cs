// File: State.cs
using Godot;
using System;

public abstract partial class State : Node
{
    // Tham chiếu đến Player và StateMachine để các State con dễ dàng sử dụng
    public Player Player { get; set; }
    public StateMachine StateMachine { get; set; }

    // Gọi 1 lần khi bắt đầu vào trạng thái này
    public virtual void Enter() {}

    // Chạy mỗi frame (giống _Process)
    public virtual void Update(double delta) {}

    // Chạy mỗi khung hình vật lý (giống _PhysicsProcess)
    public virtual void PhysicsUpdate(double delta) {}

    // Gọi 1 lần trước khi thoát khỏi trạng thái này
    public virtual void Exit() {}
}