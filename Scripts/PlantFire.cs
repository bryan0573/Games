using Godot;
using System;

public partial class PlantFire : AnimatedSprite2D
{

	[Export]
	public RigidBody2D rigid { get; set; }
	[Export]
	public Area2D area { get; set; }
	[Export]
	public CollisionShape2D colShape { get; set; }
	[Export]
	public CollisionShape2D colShape1 { get; set; }

	public override void _Ready()
	{
		rigid.BodyEntered += OnBodyEntered;
		area.AreaEntered += OnAreaEntered;
		GetParent().AddToGroup("PlantFire");
		AddToGroup("PlantFire");
	}

	public override void _PhysicsProcess(double delta)
	{

	}

	private async void OnBodyEntered(Node node) {
		if(node.IsInGroup("Fireball") || node.IsInGroup("Walls") || node.IsInGroup("Player")) {
			Explode();
		}
	}

	private async void OnAreaEntered(Node2D node) {
		if(!node.IsInGroup("PlantFire")) {
			Explode();
		}
	}

	private async void Explode() {
		Modulate = Colors.Green;
		rigid.LinearVelocity = Vector2.Zero;
		rigid.SetDeferred(RigidBody2D.PropertyName.Freeze, false);
		colShape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
		colShape1.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
		Scale = new Vector2(0.3f, 0.3f);
		Play("explode");
		await ToSignal(this, AnimatedSprite2D.SignalName.AnimationFinished);
		QueueFree();	
	}


}
