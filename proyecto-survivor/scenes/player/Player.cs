using Godot;
using System;

public partial class Player : CharacterBody2D
{
    private float _speed = 300f;

    public override void _PhysicsProcess(double delta)
    {
        var dir = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        Velocity = dir * _speed;
        MoveAndSlide();
    }
}