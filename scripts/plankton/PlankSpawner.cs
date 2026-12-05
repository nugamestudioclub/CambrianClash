using Godot;
using System;

public partial class PlankSpawner : Marker2D
{
	[Export] private PackedScene _newPlank;
	private Plankton _plankton;
	private bool can_spawn = true;
	private int current_prey;
	private int total_prey;
	private bool cooldown = true;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (GetChildCount(true) < 4 && can_spawn && cooldown)
		{
			SpawnPlankton();
		}
		if (total_prey == 6)
		{
			can_spawn = false;
		}
	}
	
	public void DestroyPlankton(Vector2 position)
	{
		_plankton.QueueFree();
	}
	
	private void SpawnPlankton()
	{
		if (_plankton != null)
		{
			cooldown = false;
			CallDeferred("GeneratePlankton");
			total_prey ++ ;
			cooldown = true;
		}
	}

	private void GeneratePlankton()
	{
		_plankton = (Plankton)_newPlank.Instantiate();
		_plankton.GlobalPosition = GlobalPosition;
		GetTree().CurrentScene.AddChild(_plankton);
	}
}
