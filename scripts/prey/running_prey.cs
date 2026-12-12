using System;
using Godot;

namespace CambrianClash.scripts.prey;

public partial class running_prey : base_prey
{
	[Export] protected creature_player _player;
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		Vector2 playerPos = _player.GlobalPosition;
		float distance = Mathf.Sqrt(Mathf.Pow(playerPos.X - GlobalPosition.X, 2) + Mathf.Pow(playerPos.Y - GlobalPosition.Y, 2));
		if (distance < 100)
		{
			_speed = 125;
			_dir = playerPos - GlobalPosition;
			_dir = -_dir.Normalized();
		}
		else
		{
			_speed = 75;
			_dir = new Vector2((float)Math.CopySign(1, _dir.X), 0);
			if (_leftCast.IsColliding())
			{
				_dir = Vector2.Right;
				_sprite2D.FlipH = true;
			}
			if (_rightCast.IsColliding())
			{
				_dir = Vector2.Left;
				_sprite2D.FlipH = false;
			}
		}
		
		UpdateStateAndMove(delta);
	}
}