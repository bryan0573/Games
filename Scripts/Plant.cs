using Godot;
using System;

public partial class Plant : Ghost
{

	[Export]
	public PackedScene plantFire { get; set; }
	private AnimatedSprite2D plantFireAnimation { get; set; }

	public override async void _Ready()
	{
		DeclareVariables();
		health = 3;
		Spawn();
		GetParent().AddToGroup("Plant");
		GetParent().AddToGroup("Enemy");
		rigid.Freeze = true;
		animation.Modulate = Colors.White;
		await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);
		rigid.Freeze = false;
		Shoot();
	}

	public override void _PhysicsProcess(double delta)
	{
		if(!isHit) {
			direction = rigid.GlobalPosition.DirectionTo(player.GlobalPosition);
			if(animation.Animation != "attack") {
				if(direction.X >= 0 && animation.Animation != "attack") {
					animation.FlipH = true;
				}
				else {
					animation.FlipH = false;
				}
			}
		}
	}

	private async void Shoot() {
		if(!isDying) {
			Animation();
			RigidBody2D fireball = plantFire.Instantiate<RigidBody2D>();
			plantFireAnimation = fireball.GetNode<AnimatedSprite2D>("AnimatedSprite2D");
			plantFireAnimation.Play("default");
			fireball.AddToGroup("PlantFire");
			fireball.AddToGroup("Enemy");
			GetTree().CurrentScene.CallDeferred(Node.MethodName.AddChild, fireball);
			fireball.GlobalPosition = rigid.GlobalPosition;
			int fireballDirection;
			if(direction.X >= 0) {
				fireballDirection = 1;
			}
			else {
				fireballDirection = -1;
			}
			fireball.LinearVelocity = new Vector2(250 * fireballDirection, 0);
			await ToSignal(GetTree().CreateTimer(GD.RandRange(1, 5)), SceneTreeTimer.SignalName.Timeout);
			Shoot(); 
		}
	}

	private async void Animation() {
		animation.Play("attack");
		await ToSignal(animation, AnimatedSprite2D.SignalName.AnimationFinished);
		animation.Play("walk");
	}

}
