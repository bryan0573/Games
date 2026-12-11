using Godot;
using System;

public partial class Ghost : Sprite2D
{
	
	public RigidBody2D rigid { get; set; }
	public CollisionShape2D colShape { get; set; }
	public Sprite2D sprite { get; set; }
	public Node2D player { get; set; }
	public Player playerScript { get; set; }
	public AnimatedSprite2D animation { get; set; }
	public AudioStreamPlayer deathSound { get; set; }
	[Export]
	public AudioStreamPlayer hitSound { get; set; }
	public Label scoreText { get; set; }
	public Label highScoreText { get; set; }
	public PackedScene enemyGhost;
	public PackedScene enemyPlant;
	public int health = 3;
	public bool isHit = false;
	public bool isTouchingPlayer = false;
	public Vector2 direction;
	private int speed;
	public bool isDying = false;
	public Tween colorTween;
	
	public override async void _Ready()
	{
		DeclareVariables();
		Spawn();
		GetParent().AddToGroup("Enemy");
		GetParent().AddToGroup("Ghost");
		rigid.BodyEntered += OnBodyEntered;
		rigid.BodyExited += OnBodyExited;
		rigid.Freeze = true;
		animation.Modulate = Colors.White;
		speed = GD.RandRange(100, 200);
		await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);
		rigid.Freeze = false;
	}

	public override void _PhysicsProcess(double delta)
	{
		if(!isHit && !isDying) {
			if(direction.X > 0) {
				animation.FlipH = false;
			}
			else {
				animation.FlipH = true;
			}
			direction = GlobalPosition.DirectionTo(player.GlobalPosition);
			rigid.LinearVelocity = direction * speed;
		}
		if(isTouchingPlayer) {
		}
	}

	public void OnBodyEntered(Node body) {
		if(body == player) {
			isTouchingPlayer = true;
		}
	}

	public void OnBodyExited(Node body) {
		GD.Print("wtf");
		if(body == player) {

			isTouchingPlayer = false;
		}
	}

	public void DeclareVariables() {
		enemyGhost = GD.Load<PackedScene>("res://Game Objects/ghost_rigid.tscn");
		enemyPlant = GD.Load<PackedScene>("res://Game Objects/plant_rigid.tscn");
		highScoreText = GetNode<Label>("../../../HUD/High Score");
		scoreText = GetNode<Label>("../../../HUD/Current Score");
		animation = GetNode<AnimatedSprite2D>("../AnimatedSprite2D");
		colShape = GetNode<CollisionShape2D>("../CollisionShape2D");
		player = GetNode<Node2D>("../../PlayerRigid/Player");
		playerScript = GetNode<Player>("../../PlayerRigid/Player");
		deathSound = GetNode<AudioStreamPlayer>("../AudioStreamPlayer");
		rigid = GetParent<RigidBody2D>();
	}

	public async void Spawn() {
		animation.Play("spawn");
		await ToSignal(animation, AnimatedSprite2D.SignalName.AnimationFinished);
		animation.Play("walk");
	}
	
	public async void Hit(int knock, bool stun) {
		health--;
		if(!rigid.IsInGroup("Plant")) {
			rigid.Mass = 1;			
		}
		if(stun) {
			int randomSound = GD.RandRange(1, 37);
			hitSound.Stream = GD.Load<AudioStream>("res://Sounds/Hit/hit" + randomSound + ".wav");
			hitSound.Play();
		}
		animation.Modulate = Colors.Red;
		isHit = true;
		if(health <= 0) {
			isDying = true;
			colorTween?.Kill();
			animation.Modulate = Colors.White;
			animation.Play("die");
			Die();
		}
		else {
			if(!rigid.IsInGroup("Plant")) {
				rigid.ApplyCentralImpulse(direction * knock);
			}
			if(stun) {
				colorTween?.Kill();
				colorTween = CreateTween();
				colorTween.SetLoops(10);
				colorTween.TweenProperty(animation, "modulate", Colors.Red, 0.05f);
				colorTween.TweenProperty(animation, "modulate", Colors.White, 0.05f);
				await ToSignal(GetTree().CreateTimer(0.2f), SceneTreeTimer.SignalName.Timeout);	
				rigid.Mass = 100000;
				rigid.LinearVelocity = Vector2.Zero;		
				await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
			}
			IsHitFalse();
		}
	}
	
	public async void IsHitFalse() {
		await ToSignal(GetTree().CreateTimer(0.1f), SceneTreeTimer.SignalName.Timeout);
		rigid.Mass = 1;
		animation.Modulate = Colors.White;
		isHit = false;
	}

	public Vector2 GenerateNewPosition() {
		Vector2 newPosition;
		newPosition = new Vector2(GD.RandRange(150, 1000), GD.RandRange(100, 550));
		while(newPosition.DistanceTo(player.GlobalPosition) < 200) {
			newPosition = new Vector2(GD.RandRange(150, 1000), GD.RandRange(100, 550));	
		}
		return newPosition;
	}
	
	public async void Die() {
		deathSound.Play();
		isHit = true;
		rigid.LinearVelocity = Vector2.Zero;
		playerScript.score++;
		if(playerScript.score >= playerScript.highScore) {
			playerScript.highScore = playerScript.score;
			playerScript.SaveHighScore(playerScript.highScore);
		}
		scoreText.Text = playerScript.score + "";
		highScoreText.Text = "High Score: " + playerScript.highScore;
		using var file = FileAccess.Open("user://highscore.txt", FileAccess.ModeFlags.Write);
		file.StoreString(playerScript.highScore.ToString());
		file.Close();
		Node2D newEnemy;
		if(GD.RandRange(1, 5) == 2) {
			newEnemy = enemyPlant.Instantiate<Node2D>();
		}
		else {
			newEnemy = enemyGhost.Instantiate<Node2D>();
		}
		GetTree().CurrentScene.GetNode("World").CallDeferred(Node.MethodName.AddChild, newEnemy);
		newEnemy.GlobalPosition = GenerateNewPosition();
		if(GD.RandRange(1, 2) == 2) { 
			Node2D newEnemy1 = enemyGhost.Instantiate<Node2D>();
			GetTree().CurrentScene.GetNode("World").CallDeferred(Node.MethodName.AddChild, newEnemy1);
			newEnemy1.GlobalPosition = GenerateNewPosition();
		}
		rigid.SetDeferred(RigidBody2D.PropertyName.Freeze, false);
		colShape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
		animation.Modulate = Colors.White;
		await ToSignal(GetTree().CreateTimer(0.4f), SceneTreeTimer.SignalName.Timeout);
		rigid.QueueFree();
	}
		
}
