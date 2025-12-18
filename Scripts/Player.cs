using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 420f;
	[Export] public float Accel = 2400f;
	[Export] public float Friction = 2600f;

	private ColorRect _lensDisc;
	private ColorRect _coreDisc;
	private ShaderMaterial _lensMat;

	private float _margin; // will be computed from disc size

	public override void _Ready()
	{
		GD.Print("Player READY");

		_lensDisc = GetNodeOrNull<ColorRect>("LensingDisc");
		_coreDisc = GetNodeOrNull<ColorRect>("PlayerDisc");

		if (_lensDisc != null)
		{
			// Center the lens disc on the Player origin
			_lensDisc.Position = -_lensDisc.Size / 2.0f;

			_lensMat = _lensDisc.Material as ShaderMaterial;
			if (_lensMat == null)
				GD.PrintErr("LensingDisc.Material is not a ShaderMaterial or is null");
		}
		else
		{
			GD.PrintErr("LensingDisc NOT FOUND as child of Player");
		}

		if (_coreDisc != null)
		{
			// Center the color wheel disc as well
			_coreDisc.Position = -_coreDisc.Size / 2.0f;
		}

		// Use half the largest disc dimension as margin so visuals stay on screen
		float lensRadius = _lensDisc != null ? Mathf.Max(_lensDisc.Size.X, _lensDisc.Size.Y) * 0.5f : 0f;
		float coreRadius = _coreDisc != null ? Mathf.Max(_coreDisc.Size.X, _coreDisc.Size.Y) * 0.5f : 0f;
		_margin = Mathf.Max(lensRadius, coreRadius);
	}

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;

		Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Vector2 target = inputDir * Speed;

		if (inputDir.Length() > 0f)
			Velocity = Velocity.MoveToward(target, Accel * dt);
		else
			Velocity = Velocity.MoveToward(Vector2.Zero, Friction * dt);

		MoveAndSlide();

		// Constrain Player so discs stay on screen
		var vp = GetViewportRect().Size;

		GlobalPosition = new Vector2(
			Mathf.Clamp(GlobalPosition.X, _margin, vp.X - _margin),
			Mathf.Clamp(GlobalPosition.Y, _margin, vp.Y - _margin)
		);
	}

	public override void _Process(double delta)
	{
		if (_lensMat == null)
			return;

		float t = (float)Time.GetTicksMsec() * 0.001f;

		// Example: pulse lens params, adjust as needed
		float r = 0.35f + 0.05f * Mathf.Sin(t * 2.0f);
		_lensMat.SetShaderParameter("radius", r);

		float strength = 0.06f + 0.02f * Mathf.Sin(t * 1.3f);
		_lensMat.SetShaderParameter("lens_strength", strength);
	}
}
