using Godot;

public partial class anomalocaris : Area2D
{
	[Export] private creature_player _player;

	[Export] private float _speedFactor = 0.5f;
	[Export] private float _YCutoff = 250;

	private float _targetY;

	private float _speed;

	private bool _active;
	private bool _movingDown = true;

	private bool _caught;
	private Timer _timer;
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
		_timer = new Timer
		{
			WaitTime = 20, // Seconds between calls
			OneShot = false, // Repeat automatically
			Autostart = true // Start immediately when added to tree
		};

		_timer.Timeout += CatchPlayer;
		AddChild(_timer);
		CatchPlayer();
	}

	private void CatchPlayer()
	{
		Vector2 playerPosition = _player.GlobalPosition;
		if (playerPosition.Y > _YCutoff) return;
		_targetY = playerPosition.Y;
		_speed = Mathf.Abs(playerPosition.Y * _speedFactor);
		GD.Print( _speed);
		GlobalPosition = new Vector2(playerPosition.X - GetNode<Sprite2D>("Sprite2D").GetRect().Size.X / 2, -GetNode<CollisionShape2D>("CollisionShape2D").Shape.GetRect().Size.Y);
		_active = true;
		_movingDown = true;
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (!_active) return;
		Vector2 newPos = GlobalPosition;
		Sprite2D child = GetNode<Sprite2D>("Sprite2D");
		if (_movingDown && GlobalPosition.Y < _targetY - GetNode<CollisionShape2D>("CollisionShape2D").Shape.GetRect().Size.Y / 3)
		{
			newPos.Y += (float)delta * _speed;
			if (_caught)
			{
				Vector2 playerPosition = new Vector2(_player.GlobalPosition.X, newPos.Y + child.GetRect().Size.Y);
				_player.GlobalPosition = playerPosition;
				_player.Caught = true;
				_movingDown = false;
			}
		} else if (_movingDown && GlobalPosition.Y > _targetY - GetNode<CollisionShape2D>("CollisionShape2D").Shape.GetRect().Size.Y / 3)
		{
			_movingDown = false;
		} else if (!_movingDown && GlobalPosition.Y > -GetNode<CollisionShape2D>("CollisionShape2D").Shape.GetRect().Size.Y - 100)
		{
			newPos.Y -= (float)delta *  350;
			if (_caught)
			{
				Vector2 playerPosition = new Vector2(_player.GlobalPosition.X, newPos.Y + child.GetRect().Size.Y);
				_player.GlobalPosition = playerPosition;
			}
			
			
		} else if (!_movingDown && GlobalPosition.Y <= -GetNode<CollisionShape2D>("CollisionShape2D").Shape.GetRect().Size.Y- 100)
		{
			_active = false;
			if (_caught)
			{
				_caught = false;
				_player.Die();
			}
		}
		GlobalPosition = newPos;
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area.IsInGroup("player_hurtbox"))
		{
			_caught = true;
		}
	}
}
