using Godot;
using System;

public partial class HUD : Node
{

	[Export] public Player player { get; set; }
	[Export] public Sprite2D pause { get; set; }
	private Tween rotationTween;
	private Tween pauseTween;

	public override void _Ready() {
		pause.Modulate = Colors.Black;
		pause.Visible = false;
	}

	public override void _Input(InputEvent @event) {
		if(@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo) {
			if(keyEvent.Keycode == Key.O && (pause.Scale.X == 3 || pause.Scale.X == 0.25f)) {
				Pause();
			}
			if(player.health <= 0 && keyEvent.Keycode == Key.Enter) {
				GetTree().Paused = false;
				GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
			} 
		}
	}

	private async void Pause() {
		if(pause.Scale.X == 0.25f || pause.Scale.X == 3) {
			if(pause.Scale.X == 3) {
				PauseVisible(); 		
			}
			else {
				pause.Visible = true;
			}
			pauseTween = CreateTween();
			rotationTween = CreateTween();
			pauseTween.SetPauseMode(Tween.TweenPauseMode.Process);
			rotationTween.SetPauseMode(Tween.TweenPauseMode.Process);
			float nextSize = 0;
			int rotationDirection = 1;
			if(GetTree().Paused) {
				nextSize = 0.25f;
				rotationDirection = -1;
			}
			else {
				nextSize = 3;
			}
			GetTree().Paused = !GetTree().Paused;
			rotationTween.TweenProperty(pause, "rotation_degrees", 360 * rotationDirection, 0.15f).AsRelative();
			pauseTween.TweenProperty(pause, "scale", new Vector2(nextSize, nextSize), 0.15f); 
		}
	}

	private async void PauseVisible() {
		await ToSignal(GetTree().CreateTimer(0.15f), SceneTreeTimer.SignalName.Timeout);	
		pause.Visible = false;
	}

}
