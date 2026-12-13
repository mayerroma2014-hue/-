using Godot;
using static Godot.Mathf;

public partial class Walker : CharacterBody3D
{
    private Camera3D _eyes = null!;
    private City _city = null!;
    private ColorRect _menu = null!;
    private Label _prompt = null!;
    private Button _resume = null!;
    private float _stride;
    private bool _paused;
    private bool OnTower => Position.Y > 15;
    private bool AtDoor => Position.DistanceTo(City.TowerDoor) < 2.55f;

    public override void _Ready()
    {
        _city = GetParent<City>();
        _eyes = GetNode<Camera3D>("Eyes");
        BuildMenu();
        Restart();
        Pause(false);
    }

    private void Restart() => Place(new(-5, .16f, 14), -.218f, .266f);

    private void Visit(Vector3 feet, float yaw, float pitch)
    {
        Place(feet, yaw, pitch);
        Pause(false);
    }

    private void Place(Vector3 feet, float yaw, float pitch)
    {
        Position = feet;
        Rotation = Vector3.Up * yaw;
        _eyes.Rotation = Vector3.Right * pitch;
        Velocity = Vector3.Zero;
        _stride = 0;
        ResetPhysicsInterpolation();
    }

    private void Pause(bool pause)
    {
        _paused = pause;
        _menu.Visible = pause;
        Input.MouseMode = pause ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
        if (pause) _resume.GrabFocus();
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (input is InputEventKey { Pressed: true, Echo: false } key)
        {
            if (key.Keycode == Key.Escape || key.Keycode == Key.F1) Pause(!_paused);
            if (key.Keycode == Key.F11)
                GetWindow().Mode = GetWindow().Mode == Window.ModeEnum.Fullscreen ? Window.ModeEnum.Windowed : Window.ModeEnum.Fullscreen;
            if (_paused) return;
            switch (key.PhysicalKeycode)
            {
                case Key.E when OnTower: Place(City.TowerDoor, Pi, 0); break;
                case Key.E when AtDoor: Place(City.Lookout, Pi - .04f, -.27f); break;
                case Key.T: _city.ChangeTime(!_city.Evening); break;
                case Key.R: Restart(); break;
            }
        }
        if (!_paused && input is InputEventMouseMotion motion)
        {
            RotateY(-motion.ScreenRelative.X * .0022f);
            _eyes.Rotation = Vector3.Right * Clamp(_eyes.Rotation.X - motion.ScreenRelative.Y * .0022f, -1.47f, 1.47f);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        _prompt.Visible = !_paused && (AtDoor || OnTower);
        if (_prompt.Visible) _prompt.Text = OnTower ? "  E   Спуститься на площадь  " : "  E   Подняться на башню  ";
        if (_paused) return;
        float dt = (float)delta;
        float Press(Key k, Key arrow) => Input.IsPhysicalKeyPressed(k) || Input.IsKeyPressed(arrow) ? 1 : 0;
        var wish = new Vector3(Press(Key.D, Key.Right) - Press(Key.A, Key.Left), 0, Press(Key.S, Key.Down) - Press(Key.W, Key.Up));
        var speed = Input.IsKeyPressed(Key.Shift) ? 6.9f : 3.85f;
        var flat = Velocity with { Y = 0 };
        flat = flat.MoveToward(Basis * wish.Normalized() * speed, dt * 29);
        Velocity = flat with { Y = IsOnFloor() ? -.6f : Velocity.Y - 20 * dt };
        MoveAndSlide();
        float distance = GetPositionDelta().Length();
        if (IsOnFloor())
        {
            _stride += distance;
            if (_stride > 1.58f)
            {
                _stride -= 1.58f;
                bool timber = Mathf.Abs(Position.X) < 2.65f && Position.Z is > 65 and < 86 ||
                    Position.X is > 163 and < 182 && Position.Z is > 85 and < 149;
                _city.GetNodeOrNull<Soundscape>("Soundscape")?.Footstep(timber);
            }
        }
        _eyes.Position = Vector3.Up * (1.65f + .019f * Sin(Tau * _stride / 1.58f) * Min(1, distance * 15));
        if (Position.Y < -2) Restart();
    }

    private void BuildMenu()
    {
        var overlay = new CanvasLayer();
        AddChild(overlay);
        _prompt = new Label { HorizontalAlignment = HorizontalAlignment.Center };
        overlay.AddChild(_prompt);
        _prompt.AddThemeFontSizeOverride("font_size", 22);
        _prompt.AddThemeStyleboxOverride("normal", new StyleBoxFlat { BgColor = new Color("142e37de"), ContentMarginTop = 10, ContentMarginBottom = 10, CornerRadiusTopLeft = 8, CornerRadiusTopRight = 8, CornerRadiusBottomLeft = 8, CornerRadiusBottomRight = 8 });
        _prompt.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.CenterBottom);
        _prompt.OffsetTop = -100;
        _prompt.OffsetBottom = -55;
        _menu = new ColorRect { Color = new Color("122835db") };
        overlay.AddChild(_menu);
        _menu.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var center = new CenterContainer();
        _menu.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var column = new VBoxContainer();
        center.AddChild(column);
        column.AddThemeConstantOverride("separation", 14);
        void Text(string text, int size, string color)
        {
            var label = new Label { Text = text, HorizontalAlignment = HorizontalAlignment.Center };
            label.AddThemeFontSizeOverride("font_size", size);
            label.AddThemeColorOverride("font_color", new Color(color));
            column.AddChild(label);
        }
        Button Action(string text, System.Action action)
        {
            var button = new Button { Text = text, CustomMinimumSize = new(365, 50) };
            button.AddThemeFontSizeOverride("font_size", 21);
            button.Pressed += action;
            column.AddChild(button);
            return button;
        }
        Text("Порт-Азур", 50, "ffedc4");
        Text("WASD или стрелки — идти   ·   Shift — бежать\nМышь — осмотреться   ·   F11 — полный экран\nE у двери башни — смотровая площадка", 20, "f8f3e6");
        _resume = Action("Продолжить   ·   Esc", () => Pause(false));
        Action("День / вечер   ·   T", () => { _city.ChangeTime(!_city.Evening); Pause(false); });
        Action("Вернуться на площадь   ·   R", () => { Restart(); Pause(false); });
        var routes = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        column.AddChild(routes);
        void Option(HBoxContainer row, string text, System.Action action)
        {
            var button = new Button { Text = text, CustomMinimumSize = new(162, 45) };
            button.AddThemeFontSizeOverride("font_size", 18);
            button.Pressed += action;
            row.AddChild(button);
        }
        Option(routes, "Канал", () => Visit(new(0, .18f, -59), 0, .13f));
        Option(routes, "Площадь Дуомо", () => Visit(new(5, .18f, -223), .1f, .31f));
        Option(routes, "Деловой центр", () => Visit(new(116, .18f, -220), -Pi / 2, .32f));
        var walks = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        column.AddChild(walks);
        void Enter(Block block) => Visit(block.Entry, block.EntryYaw, .18f);
        Option(walks, "Дворики Борго", () => Enter(_city.Plan.Passage));
        Option(walks, "Крытый рынок", () => Enter(_city.Plan.Market));
        Option(walks, "Луна-парк", () => Visit(new(112.5f, .18f, 82.7f), -2.14f, .296f));
        Text("Номер города", 18, "ffedc4");
        var generator = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        column.AddChild(generator);
        var seed = new SpinBox { MinValue = 1, MaxValue = 999999, Step = 1, Value = _city.CitySeed, CustomMinimumSize = new(162, 45) };
        seed.GetLineEdit().AddThemeFontSizeOverride("font_size", 20);
        generator.AddChild(seed);
        void Rebuild(int number)
        {
            seed.Value = number;
            _city.Generate(number);
            Visit(new(0, .18f, -59), 0, .13f);
        }
        Option(generator, "Построить", () => { seed.Apply(); Rebuild((int)seed.Value); });
        Option(generator, "Случайный", () => Rebuild(GD.RandRange(1, 999999)));
        Action("Выйти", () => GetTree().Quit());
    }
}
