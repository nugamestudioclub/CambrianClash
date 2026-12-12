using Godot;

namespace CambrianClash.scripts.prey;

public partial class base_prey : CharacterBody2D
{
	protected enum States
	{
		Active,
		Vulnerable
	}

	[Signal] public delegate void HitEventHandler();

	[Export] protected Vector2 _dir = Vector2.Right;
	protected float _kbPower = 150f;
	[Export] protected int _pointVal = 100;
	[Export] protected PackedScene _pointsScene;
	[Export] protected AudioStreamPlayer _sound;
	[Export] protected NodePath _eatenSFX;

	protected States _enemyState = States.Active;
	protected bool _canEat = false;
	protected int _speed = 50;
	[Export] protected int _velocityCap = 150;
	protected float _gravityFactor = 0.1f;
	protected int _randomFactor = GD.RandRange(1,2);

	protected Sprite2D _sprite2D;
	protected Area2D _area2D;
	protected RayCast2D _leftCast;
	protected RayCast2D _rightCast;

	public override void _Ready()
	{
		_sprite2D = GetNode<Sprite2D>("Sprite2D");
		_area2D = GetNode<Area2D>("Area2D");
		_leftCast = GetNode<RayCast2D>("leftCast");
		_rightCast = GetNode<RayCast2D>("rightCast");

		// Ensure safe signal connection without editor/code conflicts
		_area2D.AreaEntered += _OnArea2DAreaEntered;

		_area2D.BodyEntered += _OnArea2DBodyEntered;
		
		if (_randomFactor == 1)
		{
			_dir = Vector2.Left;
			_sprite2D.FlipH = false;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		// Direction updates based on raycasts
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
		
		UpdateStateAndMove(delta);
		
	}

	public void UpdateStateAndMove(double delta)
	{
		Vector2 velocity = Velocity;

		if (_enemyState == States.Vulnerable)
		{
			velocity += GetGravity() * (float)delta * _gravityFactor;
			_sprite2D.FlipV = true;
			//velocity.X = 0; // Freeze horizontal movement while vulnerable
		}
		else if (_enemyState == States.Active)
		{
			_sprite2D.FlipV = false;
			velocity = _dir * _speed;
			if (_area2D.GetOverlappingAreas().Count != 0 && _area2D.GetOverlappingAreas()[0].IsInGroup("player_hitbox"))
			{
				Knockback();
				TriggerVulnerableState();
			}
		}
		
		if (IsOnFloor() && _enemyState == States.Vulnerable)
		{
			velocity.X = 0;
		}
		velocity.Y = Mathf.Clamp(velocity.Y, -_velocityCap, _velocityCap);
		Velocity = velocity;

		MoveAndSlide();
	}
	
	protected async void TriggerVulnerableState()
	{
		// Guard: Avoid restarting if already vulnerable
		if (_enemyState == States.Vulnerable) return;

		_enemyState = States.Vulnerable;
		_canEat = false;
		EmitSignal(base_prey.SignalName.Hit);

		// Wait 0.2s before prey can be eaten
		await ToSignal(GetTree().CreateTimer(0.2f), SceneTreeTimer.SignalName.Timeout);
		if (!IsInstanceValid(this) || _enemyState != States.Vulnerable) return;

		_canEat = true;

		// 7 seconds vulnerable window
		await ToSignal(GetTree().CreateTimer(7.0f, false), SceneTreeTimer.SignalName.Timeout);
		if (!IsInstanceValid(this) || _enemyState != States.Vulnerable) return;

		// Reset back to active state if surviving
		_enemyState = States.Active;
		_canEat = false;
	}

	protected void _OnArea2DAreaEntered(Area2D area)
	{
		GD.Print($"[{Name}] AreaEntered by '{area.Name}' | Groups: {string.Join(", ", area.GetGroups())}");
		if (area.IsInGroup("player_hitbox"))
		{
			Knockback();
			TriggerVulnerableState();
		}
	}

	protected void _OnArea2DBodyEntered(Node2D body)
	{
		GD.Print($"[{Name}] BodyEntered by '{body.Name}' | State: {_enemyState} | CanEat: {_canEat}");
		if (body.IsInGroup("player") && _enemyState == States.Vulnerable && _canEat)
		{
			Eaten();
		}
	}
	
	protected void Knockback()
	{
		Vector2 velocity = Velocity;
		Vector2 knockbackDirection = -velocity.Normalized() * _kbPower;
		velocity.X = knockbackDirection.X;
		Velocity = velocity;
		MoveAndSlide();
		GD.Print("Bump!");
		GD.Print($"[{Name}] knockback: '{knockbackDirection}'");
	}

	protected void Eaten()
	{
		_enemyState = States.Active;
		_canEat = false;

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
		
		// Remove the enemy cleanly on the next frame
		CallDeferred(Node.MethodName.QueueFree);
	}
}