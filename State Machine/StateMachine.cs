// File: StateMachine.cs
using Godot;
using System;
using System.Collections.Generic;

public partial class StateMachine : Node
{
    [Export] public NodePath InitialStatePath;
    
    private State _currentState;
    private Dictionary<string, State> _states = new Dictionary<string, State>();

    public void Initialize(Player player)
    {
        // Duyệt qua tất cả các node con (chính là các State)
        foreach (Node child in GetChildren())
        {
            if (child is State state)
            {
                // Lưu state vào từ điển với tên in thường để dễ tìm
                _states[state.Name.ToString().ToLower()] = state;
                state.Player = player;
                state.StateMachine = this;
            }
        }

        // Thiết lập trạng thái ban đầu
        if (InitialStatePath != null)
        {
            _currentState = GetNode<State>(InitialStatePath);
            _currentState.Enter();
        }
    }

    public void Update(double delta)
    {
        _currentState?.Update(delta);
    }

    public void PhysicsUpdate(double delta)
    {
        _currentState?.PhysicsUpdate(delta);
    }

    // Hàm dùng để chuyển trạng thái
    public void TransitionTo(string stateName)
    {
        stateName = stateName.ToLower();
        if (!_states.ContainsKey(stateName) || _currentState == _states[stateName])
            return;

        _currentState?.Exit();
        _currentState = _states[stateName];
        _currentState?.Enter();
    }
}