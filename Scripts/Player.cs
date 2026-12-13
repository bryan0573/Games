using Godot;
using System;

public partial class Player : Sprite2D
{
	[Export]
	public RigidBody2D rigid { get; set; }
	[Export(PropertyHint.File, "*.tscn")]
	public string ScenePath { get; set; }
	[Export]
	public PackedScene fireball1 { get; set; }
	[Export]
	public AnimatedSprite2D animatedSprite;
	[Export]
	public CollisionShape2D colShape { get; set; }
	[Export]
	public Line2D trail { get; set; }
	[Export]
	public AudioStreamPlayer shootSound { get; set; }
	[Export]
	public AudioStreamPlayer hurtSound { get; set; }
	[Export]
	public AudioStreamPlayer rollSound { get; set; }
	[Export]
	public AudioStreamPlayer tornadoSound { get; set; }
	[Export]
	public Label scoreText;
	[Export]
	public Label highScoreText { get; set; }
	[Export]
	public Node2D healthDisplay { get; set; }
	[Export]
	public Node2D world { get; set; }
	[Export]
	public TextureRect wallpaper { get; set; }
	public Sprite2D health0;
	public Sprite2D health1;
	public Sprite2D health2;
	public Sprite2D health3;
	private Tween colorTween;
	private Node2D enemyTouched;
	public int score = 0; 
	public int highScore;
	public String savedHighScore = "user://highscore.txt";
	private Sprite2D fireball;
	public string direction = "d";
	private bool isHit = false;
	public bool isTouching = false;
	private int health = 3;
	private int speed = 25000;
	private bool rollTrail = false;
	private bool isTornado = false;
	private bool w = Input.IsKeyPressed(Key.W);
	private bool a = Input.IsKeyPressed(Key.A);
	private bool s = Input.IsKeyPressed(Key.S);
	private bool d = Input.IsKeyPressed(Key.D);
	private RandomNumberGenerator rng = new RandomNumberGenerator();

	public override async void _Ready() {
		rng.Randomize();
		PackedScene scene = GD.Load<PackedScene>(ScenePath);
		health0 = GetNode<Sprite2D>("../../../HUD/Health/0");
		health1 = GetNode<Sprite2D>("../../../HUD/Health/1");
		health2 = GetNode<Sprite2D>("../../../HUD/Health/2");
		health3 = GetNode<Sprite2D>("../../../HUD/Health/3");
		Health();
		//savedHighScore = "user://highscore.txt";
		LoadHighScore(); 
		//SaveHighScore(highScore);
		rigid.BodyEntered += OnBodyEntered;
		rigid.BodyExited += OnBodyExited;
		trail.TopLevel = true;
		trail.ClearPoints();
	}
	
	private void OnBodyEntered(Node body) {
		enemyTouched = (Node2D) body;
		Ghost ghost = null;
		if(body.IsInGroup("Ghost")) {
			ghost = body.GetNodeOrNull<Ghost>("Ghost");
			isTouching = true;
		}
		else if(body.IsInGroup("Plant")) {
			ghost = body.GetNodeOrNull<Ghost>("Plant");
			isTouching = true;
		}
		if(!isTornado && (body.IsInGroup("PlantFire") && !isHit && !isTornado)) {
			enemyTouched = (Node2D) body;
			Hurt(enemyTouched);
		}
		else if(body.IsInGroup("Enemy") && isTornado) {
			if(body.IsInGroup("Plant")) {
				ghost = body.GetNodeOrNull<Ghost>("Plant");
			}
			else if(body.IsInGroup("Ghost")){
				ghost = body.GetNodeOrNull<Ghost>("Ghost");				
			}
			if(ghost != null) {
				ghost.Hit(-100, true);
			}
		}
	}

	private void OnBodyExited(Node body) {
		isTouching = false;
	}
	
	public override void _PhysicsProcess(double delta) {
		if(!isHit || isTornado) {
			movement();
		}
		if(rollTrail) {
			trail.AddPoint(trail.ToLocal(GlobalPosition));
			if(trail.GetPointCount() > 32) {
				trail.RemovePoint(0);
			}
		}
		if(isTouching &&(enemyTouched.IsInGroup("Enemy") || enemyTouched.IsInGroup("Plant")) && !isTornado && !isHit) {
			Ghost touchedEnemy = null;
			if(enemyTouched.IsInGroup("Plant")) {
				touchedEnemy = enemyTouched.GetNodeOrNull<Ghost>("Plant");			
			}
			else if(enemyTouched.IsInGroup("Enemy")) {
				touchedEnemy = enemyTouched.GetNodeOrNull<Ghost>("Ghost");
			}

			if(rigid.GetCollidingBodies().Count > 0 && touchedEnemy != null && !touchedEnemy.isHit) {
				Hurt(enemyTouched);
			}
		}
		else if(isTouching && !isTornado && !isHit && enemyTouched.IsInGroup("PlantFire")) {
			Hurt(enemyTouched);
		}
	}

	public void Hurt(Node2D enemy) {
		isTouching = false;
		CameraShake();
		HurtSound();
		Vector2 direction = GlobalPosition.DirectionTo(enemyTouched.GlobalPosition);
		isHit = true;
		rigid.SetCollisionLayerValue(1, false);
		rigid.SetCollisionMaskValue(2, false);
		rigid.LinearVelocity = direction * -800f;
		health--;
		Health();
		if(health <= 0) {
			PhysicsServer2D.SetActive(false);
			SaveHighScore(score);
		} 
		IsHitFalse(0.1f);
	}

	private void Health() {
		if(health == 3) {
			health3.Visible = true;
			health0.Visible = false;
			health1.Visible = false;
			health2.Visible = false;
		}
		else if(health == 2) {
			health2.Visible = true;
			health0.Visible = false;
			health1.Visible = false;
			health3.Visible = false;
		}
		else if(health == 1) {
			health1.Visible = true;
			health0.Visible = false;
			health2.Visible = false;
			health3.Visible = false;
		}
		else if(health == 0) {
			health0.Visible = true;
			health1.Visible = false;
			health2.Visible = false;
			health3.Visible = false;
		}
	}

	private void HurtSound() {
		int randomSound = GD.RandRange(1, 15);
		hurtSound.Stream = GD.Load<AudioStream>("res://Sounds/Hurt/hurt" + randomSound + ".wav");
		hurtSound.Play();
	}

	public void LoadHighScore() {
		if (!FileAccess.FileExists(savedHighScore))
		{
			//highScore = 0;
			return;
		}
		FileAccess file = FileAccess.Open(savedHighScore, FileAccess.ModeFlags.Read);
		highScore = int.Parse(file.GetAsText());
		highScoreText.Text = "High Score: " + highScore;
		GD.Print(int.Parse(file.GetAsText()));
		//file.Close();
	}

	public void SaveHighScore(int currentScore) {
		if(currentScore <= highScore) {
			highScoreText.Text = "High Score: " + highScore;
			return;
		}
		highScore = currentScore;
		highScoreText.Text = "High Score: " + highScore;
		using var file = FileAccess.Open(savedHighScore, FileAccess.ModeFlags.Write);
		file.StoreString(highScore.ToString());
		file.Close();
		GD.Print(highScore);
		FileAccess file1 = FileAccess.Open(savedHighScore, FileAccess.ModeFlags.Read);
		GD.Print(file1.GetAsText() + "");
		file1.Close();
	}

	public void movement() {
		w = Input.IsKeyPressed((Key.W));
		a = Input.IsKeyPressed((Key.A));
		s = Input.IsKeyPressed((Key.S));
		d = Input.IsKeyPressed((Key.D));
		if(!isHit || (isTornado)) {
			if(w && !s) {
				if(!a && !d) {
					if(!isTornado) {
						animatedSprite.Play("walkUp");					
					}
					direction = "w";
					speed = 100000;
				}
				else if(a) {
					direction = "wa";
					speed = 80000;
				}
				else if(d) {
					direction = "wd";
					speed = 80000;
				}
			rigid.ApplyCentralForce(new Vector2(0, -speed));
			}
			if(s && !w) {
				if(!isTornado) {
					animatedSprite.Play("walkDown");				
				}
				if(!a && !d) {
					direction = "s";
					speed = 100000;
				}
				else if(a) {
					direction = "sa";
					speed = 80000;
				}
				else if(d) {
					direction = "sd";
					speed = 80000;
				}
				rigid.ApplyCentralForce(new Vector2(0, speed));
			}
			if(a && !d) {
				if(!w && !s) {
					direction = "a";
					speed = 100000;
				}
				rigid.ApplyCentralForce(new Vector2(-speed, 0));
				animatedSprite.FlipH = false;
				if(!isTornado) {
					animatedSprite.Play("walkLeft");
				}
			}
			if(d && !a) {
				if(!w && !s) {
					direction = "d";
					speed = 100000; 
				}
				rigid.ApplyCentralForce(new Vector2(speed, 0));
				animatedSprite.FlipH = false;
				if(!isTornado) {
					animatedSprite.Play("walkRight");
				}
			}
		}
		if(((!w && !s && !a && !d) || (a && d) || (w && s))) {
			if(isTornado) {
				animatedSprite.Play("tornado");
			}
			else if(direction == "a" || direction == "wa" || direction == "sa") {
				animatedSprite.FlipH = true;
				animatedSprite.Play("default");
			}
			else if(direction == "w") {
				animatedSprite.Play("walkUp");
			}
			else {
				animatedSprite.FlipH = false;
				animatedSprite.Play("default");
			}
		}
		rigid.LinearVelocity = Vector2.Zero;			
	}

	private async void CameraShake() {
		Vector2 originalPosition = world.Position;
		Vector2 originalWallpaperPosition = wallpaper.Position;
		float elapsed = 0f;
		while(elapsed < 0.1f) {
			Vector2 randomPosition = new Vector2(rng.RandfRange(-10, 10), rng.RandfRange(-10, 10));
			world.Position = originalPosition + randomPosition;
			wallpaper.Position = originalWallpaperPosition + randomPosition;
			await ToSignal(GetTree().CreateTimer(0.02f), SceneTreeTimer.SignalName.Timeout);
			elapsed += 0.02f;
		}
		world.Position = originalPosition;
		wallpaper.Position = originalWallpaperPosition;
	}

	public async void IsHitFalseRoll(float time) {
		await ToSignal(GetTree().CreateTimer(time), SceneTreeTimer.SignalName.Timeout);
		rollTrail = false;
		if(trail.GetPointCount() >= 0) {
			for(int x = trail.GetPointCount() - 1; x >= 0; x--) {
				trail.RemovePoint(x);
			}
		}
		rigid.SetCollisionLayerValue(1, true);
		rigid.SetCollisionMaskValue(2, true);
		animatedSprite.Modulate = Colors.White;
		rigid.LinearVelocity = Vector2.Zero;
		isHit = false;
	}
	
	public async void IsHitFalse(float time) {
		await ToSignal(GetTree().CreateTimer(time), SceneTreeTimer.SignalName.Timeout);
		rollTrail = false;
		if(trail.GetPointCount() >= 0) {
			for(int x = trail.GetPointCount() - 1; x >= 0; x--) {
				trail.RemovePoint(x);
			}
		}
		rigid.LinearVelocity = Vector2.Zero;
		isHit = false;
		colorTween = CreateTween();
		colorTween.SetLoops(8);
		colorTween.TweenProperty(animatedSprite, "modulate", Colors.Red, 0.05f);
		colorTween.TweenProperty(animatedSprite, "modulate", Colors.White, 0.05f);
		await ToSignal(GetTree().CreateTimer(0.8f), SceneTreeTimer.SignalName.Timeout);
		rigid.SetCollisionLayerValue(1, true);
		rigid.SetCollisionMaskValue(2, true);
	}
	
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
		{
			if (keyEvent.Keycode == Key.Space && !isHit) {
				Shoot();
			}
			if(keyEvent.Keycode == Key.M && !isHit && !isTornado) {
				Roll();
			}
			if(keyEvent.Keycode == Key.N && !isHit) {
				Tornado();
			}
			if(health <= 0 && keyEvent.Keycode == Key.Enter) {
				GetTree().ReloadCurrentScene();
				PhysicsServer2D.SetActive(true);
			} 
		}
	}
	
	public void Shoot() {
		shootSound.Play();
		Node2D fireball = fireball1.Instantiate<Node2D>();
		AddChild(fireball);
	}

	private async void Tornado() {
		isHit = true;
		isTornado = true;
		colorTween?.Kill();
		animatedSprite.Modulate = Colors.Cyan;
		animatedSprite.Play("tornado");
		tornadoSound.Play();
		Tween tornadoSize = CreateTween();
		Tween colSize = CreateTween();
		tornadoSize.TweenProperty(animatedSprite, "scale", new Vector2(1.2f, 1.2f), 0.2f);
		colSize.TweenProperty(colShape, "scale", new Vector2(1.5f, 1.5f), 0.2f);
		tornadoSize.TweenProperty(animatedSprite, "scale", new Vector2(0.8f, 0.8f), 0.2f);
		colSize.TweenProperty(colShape, "scale", new Vector2(1, 1), 0.2f);
		await ToSignal(GetTree().CreateTimer(0.4f), SceneTreeTimer.SignalName.Timeout);
		isTornado = false;
		animatedSprite.Modulate = Colors.White;
		rigid.SetCollisionLayerValue(1, true);
		rigid.SetCollisionMaskValue(2, true);
		isHit = false;
	}

	public void Roll() {
		if(!isHit && !isTornado) {
			rollSound.Play();
			colorTween?.Kill();
			isHit = true;
			animatedSprite.Modulate = Colors.Cyan;
			rollTrail = true;
			rigid.LinearVelocity = Vector2.Zero;
			rigid.SetCollisionLayerValue(1, false);
			rigid.SetCollisionMaskValue(2, false);
			Tween rotationTween = CreateTween();
			Tween sizeTween = CreateTween();
			if(direction == "a") {
				rotationTween.TweenProperty(this, "rotation_degrees", -360, 0.25f).AsRelative();
			}
			else {
				rotationTween.TweenProperty(this, "rotation_degrees", 360, 0.25f).AsRelative();		
			}
			sizeTween.TweenProperty(this, "scale", new Vector2(0.5f, 0.5f), 0.125f);
			sizeTween.TweenProperty(this, "scale", new Vector2(1, 1), 0.125f);
			if(direction == "w") {
				rigid.ApplyCentralImpulse(new Vector2(0, -800f));
			}
			else if(direction == "wd") {
				rigid.ApplyCentralImpulse(new Vector2(600f, -600f));
			}
			else if(direction == "d") {
				rigid.ApplyCentralImpulse(new Vector2(800f, 0));
			}
			else if(direction == "sd") {
				rigid.ApplyCentralImpulse(new Vector2(600f, 600f));
			}
			else if(direction == "s") {
				rigid.ApplyCentralImpulse(new Vector2(0, 800f));
			}
			else if(direction == "sa") {
				rigid.ApplyCentralImpulse(new Vector2(-600f, 600f));
			}
			else if(direction == "a") {
				rigid.ApplyCentralImpulse(new Vector2(-800f, 0));
			}
			else if(direction == "wa") {
				rigid.ApplyCentralImpulse(new Vector2(-600f, -600f));
			}
			IsHitFalseRoll(0.25f);
		}
	}
	
}
