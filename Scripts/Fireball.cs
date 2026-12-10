using Godot;
using System;
using System.Threading.Tasks;

public partial class Fireball : RigidBody2D
{
	[Export]
	public RigidBody2D rigid { get; set; }
	[Export]
	public Area2D area { get; set; }
	[Export]
	public AnimatedSprite2D animation { get; set; }
	[Export]
	public Line2D trail { get; set; }
	[Export]
	public CollisionShape2D colShape { get; set; }
	[Export]
	public CollisionShape2D colShape1 { get; set; }
	public Player player;
	private Sprite2D sprite;
	private bool finishedSpawning = false;
	private string direction;
	private int time;
	public static int instance;
	private Vector2 trailPos;
	
	public override async void _Ready()
	{
		player = GetTree().CurrentScene.FindChild("Player", recursive: true, owned: false) as Player;
		GetParent().AddToGroup("Fireball");
		AddToGroup("Fireball");
		AddToGroup("Player");
		GetParent().AddToGroup("Player");
		trail.TopLevel = true;
		trail.ClearPoints();
		area.AreaEntered += OnHitboxAreaEntered;
		area.BodyEntered += OnHitboxBodyEntered;
		direction = player.direction;
		Vector2 startPosition = Vector2.Zero;
		trailPos = Vector2.Zero;
		if(direction == "w") {
			startPosition = new Vector2(-8, -20);
			trailPos = new Vector2(0, -12);
			rigid.LinearVelocity = new Vector2(0, -1500);
		}
		else if(direction == "wa") {
			startPosition = new Vector2(-50, -20);
			trailPos = new Vector2(-10, -10);
			rigid.LinearVelocity = new Vector2(-750, -750);
		}
		else if(direction == "s") {
			startPosition = new Vector2(-12, 50);
			trailPos = new Vector2(0, 12);
			rigid.LinearVelocity = new Vector2(0, 1500);
		}
		else if(direction == "sd") {
			startPosition = new Vector2(30, 50);
			trailPos = new Vector2(10, 10);
			rigid.LinearVelocity = new Vector2(750, 750);
		}
		else if(direction == "d") {
			startPosition = new Vector2(10, 10);
			trailPos = new Vector2(10, 0);
			rigid.LinearVelocity = new Vector2(1500, 0);
		}
		else if(direction == "a") {
			startPosition = new Vector2(-35, 10);
			trailPos = new Vector2(-10, 0);
			rigid.LinearVelocity = new Vector2(-1500, 0);
		}
		else if(direction == "wd") {
			startPosition = new Vector2(40, -20);
			trailPos = new Vector2(10, -10);
			rigid.LinearVelocity = new Vector2(750, -750);
		}
		else if(direction == "sa") {
			startPosition = new Vector2(-50, 35);
			trailPos = new Vector2(-10, 10);
			rigid.LinearVelocity = new Vector2(-750, 750);
		}
		rigid.SetDeferred(PropertyName.GlobalPosition, player.GlobalPosition + startPosition);
		finishedSpawning = true;
		sprite = GetNode<Sprite2D>("Fireball");
		sprite.Scale = new Vector2(0.1f, 0.1f);
		TopLevel = true;
		animation.Play("default1");
	}
	
	private void OnHitboxAreaEntered(Node2D node) {
		if(!node.IsInGroup("Player")) {
			Explode();
		}
	}
	
	private async void OnHitboxBodyEntered(Node2D node) {
		if(node.IsInGroup("Enemy") && !node.IsInGroup("PlantFire")) {
			Sprite2D sprite;
			if(node.IsInGroup("Plant")) {
				sprite = node.GetNode<Sprite2D>("Plant");
			}
			else {
				sprite = node.GetNode<Sprite2D>("Ghost");				
			}
			if(sprite is Ghost ghost) {
				ghost.Hit(-500, false);
				Explode();
			}			
		}
		if(!node.IsInGroup("Player") && (node.IsInGroup("PlantFire") || node.IsInGroup("Walls"))) {
			Explode();
		}
		else if(!node.IsInGroup("Player") || node.IsInGroup("Walls")) {
			Explode();
		}
	}
	
	public override void _PhysicsProcess(double delta) {
		Shoot();
	}

	public async void Explode() {
		rigid.LinearVelocity = Vector2.Zero;
		animation.Modulate = Colors.Cyan;
		animation.Play("explode");
		rigid.SetDeferred(RigidBody2D.PropertyName.Freeze, true);
		colShape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
		colShape1.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
		animation.Scale = new Vector2(3, 3);
		await ToSignal(animation, AnimatedSprite2D.SignalName.AnimationFinished);
		QueueFree();	
	}
	
	public async void Shoot() {
		if(direction == "w") {
			animation.RotationDegrees = 90f;
		}
		else if(direction == "wa") {
			animation.RotationDegrees = 45f;
		}
		else if(direction == "wd") {
			animation.RotationDegrees = 135f;
		}
		else if(direction == "s") {
			animation.RotationDegrees = -90f;
		}
		else if(direction == "sa") {
			animation.RotationDegrees = -45f;
		}
		else if(direction == "sd") {
			animation.RotationDegrees = -135f;
		}
		else if(direction == "a") {
		}
		else if(direction == "d") {
			animation.RotationDegrees = 180f;
		}
		if(GlobalPosition != Vector2.Zero) {
			trail.AddPoint(trail.ToLocal(animation.GlobalPosition) + trailPos);
			if(trail.GetPointCount() > 12) {
				trail.RemovePoint(0);
			}
		}
	}

	
}
