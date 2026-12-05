using Godot;
using System;

public partial class Plankton : Area2D
{
	private double d = 0f;
	private double radius = 100f;
	private double speed = 2f;
	private double dir_x = 0.5f;
	private double dir_y = 0.5f;

	[Export] private PackedScene _pointsScene;
	[Export] private int _pointVal = 100;

	[Export] private double X_OFF;
	[Export] private double Y_OFF;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		X_OFF = Position.X;
		Y_OFF = Position.Y;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		//d += delta;
		//X_OFF += dir_x;
		//Y_OFF += dir_y;
		//Vector2 newPosition = new Vector2(Mathf.Sin(d * speed) * radius, Mathf.Cos(d* speed)* radius) + new Vector2(X_OFF,Y_OFF);
		//Position = newPosition;
	}
	
	private void Eaten()
	{
		if (_pointsScene != null)
		{
			label pointsInstance = (label)_pointsScene.Instantiate();

			pointsInstance.PointVal = _pointVal;
			GetTree().CurrentScene.AddChild(pointsInstance);

			if (pointsInstance is label label2)
			{
				label2.GlobalPosition = GlobalPosition;
			}
			else if (pointsInstance is Control control)
			{
				control.GlobalPosition = GlobalPosition;
			}

		}
		// add points to total
		score.Instance._AddPoints(_pointVal);
		
		// Remove the plankton cleanly on the next frame
		CallDeferred(Node.MethodName.QueueFree);
	}
}
