using Godot;
using System;

public partial class TouchControls : VirtualJoystick
{

	public Vector2 direction { get; private set; } = Vector2.Zero;
	[Export] public float Radius = 75f;
	private int touchIndex = -1;
	private Vector2 center;

	public override void _Ready()
	{
		center = Size / 2;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventScreenTouch touch)
		{
			if (touch.Pressed && touchIndex == -1)
			{
				if (GetGlobalRect().HasPoint(touch.Position))
				{
					touchIndex = touch.Index;
					UpdateJoystick(touch.Position);
				}
			}
			else if (!touch.Pressed && touch.Index == touchIndex)
			{
				touchIndex = -1;
				direction = Vector2.Zero;
			}
		}

		if (@event is InputEventScreenDrag drag && drag.Index == touchIndex)
		{
			UpdateJoystick(drag.Position);
		}
	}

	private void UpdateJoystick(Vector2 screenPosition)
	{
		Vector2 localPosition = screenPosition - GlobalPosition;
		Vector2 offset = localPosition - center;

		direction = offset.LimitLength(Radius) / Radius;
	}

}
