using System;
using Godot;

public partial class Player : CharacterBody3D
{
	[Export] private float _speed = 0f;
	[Export] private float _acceleration = 0f;
	[Export] private float _friction = 0f;
	private Vector3 _velocity = Vector3.Zero;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	public override void _PhysicsProcess(double delta)
	{
		//Get a reference to our current velocity
		_velocity = Velocity;
		//input
		Vector2 inputData = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		Vector3 movementDirection = new Vector3(inputData.X, 0f, inputData.Y);
		
		if (movementDirection != Vector3.Zero)
		{
			_velocity.X = Mathf.MoveToward(_velocity.X, movementDirection.X * _speed, _acceleration * (float)delta);
			_velocity.Z = Mathf.MoveToward(_velocity.Z, movementDirection.Z * _speed, _acceleration * (float)delta);
		}
		else
		{
			_velocity.X = Mathf.MoveToward(_velocity.X, 0, _friction * (float)delta);
			_velocity.Z = Mathf.MoveToward(_velocity.Z, 0, _friction * (float)delta);
		}
		
		
		Velocity = _velocity;
		MoveAndSlide();

	}
}
