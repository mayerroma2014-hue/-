using Godot;
using System;
using static Godot.Mathf;

[Tool]
public partial class City : Node3D
{
    private ShaderMaterial _paint = null!, _sky = null!, _sea = null!;
    private DirectionalLight3D _sun = null!;
    private Godot.Environment _air = null!;
    private float _light;
    private Node3D? _streets;
    [Export(PropertyHint.Range, "1,999999,1")] public int CitySeed { get; set; } = 8709;
    internal CityPlan Plan { get; private set; } = null!;
    public bool Evening { get; private set; }
    public static readonly Vector3 TowerDoor = new(0, 0, -7.2f);
    public static readonly Vector3 Lookout = new(1.08f, 16.86f, -8.74f);

    public override void _Ready()
    {
        // A headless editor only imports or exports assets and may unload C# mid-build.
        if (Engine.IsEditorHint() && DisplayServer.GetName() == "headless") return;
        var district = new Node3D { Name = "Port" };
        AddChild(district);
        _paint = new ShaderMaterial { Shader = GD.Load<Shader>("res://World/City.gdshader") };
        _sky = new ShaderMaterial { Shader = GD.Load<Shader>("res://World/Sky.gdshader") };
        _sea = new ShaderMaterial { Shader = GD.Load<Shader>("res://World/Bay.gdshader") };
        _air = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Sky,
            Sky = new Sky { SkyMaterial = _sky },
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightSkyContribution = 0,
            TonemapMode = Godot.Environment.ToneMapper.Filmic,
            TonemapWhite = 5.7f,
            TonemapExposure = .96f,
            AdjustmentEnabled = true,
            AdjustmentContrast = 1.1f,
            AdjustmentSaturation = 1.03f,
            SsaoEnabled = true,
            SsaoRadius = 1.35f,
            SsaoIntensity = 3.6f,
            SsaoPower = 1.45f,
            SsaoDetail = .92f,
            SsaoLightAffect = .68f,
            GlowEnabled = true,
            GlowIntensity = .34f,
            GlowHdrThreshold = 1.62f,
            FogEnabled = true,
            FogDensity = .00058f,
            FogSkyAffect = 0,
            FogSunScatter = .05f,
            FogAerialPerspective = .22f
        };
        district.AddChild(new WorldEnvironment { Environment = _air });
        _sun = new DirectionalLight3D
        {
            ShadowEnabled = true,
            ShadowBias = .027f,
            ShadowNormalBias = .92f,
            ShadowBlur = 1.5f,
            DirectionalShadowMaxDistance = 112,
            DirectionalShadowBlendSplits = true
        };
        district.AddChild(_sun);
        var sea = new PlaneMesh { Size = new(2900, 2900), SubdivideDepth = 254, SubdivideWidth = 254 };
        district.AddChild(new MeshInstance3D
        {
            Name = "Bay",
            Mesh = sea,
            MaterialOverride = _sea,
            Position = new(0, -1.05f, 0),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
        });
        Generate(CitySeed);
        if (!Engine.IsEditorHint() && AudioServer.GetDriverName() != "Dummy") AddChild(new Soundscape());
        SetProcess(false);
    }

    public void Generate(int seed)
    {
        CitySeed = Clamp(seed, 1, 999999);
        Plan = new CityPlan(CitySeed);
        _streets?.Free();
        _streets = new Node3D { Name = "Streets" };
        AddChild(_streets);
        new Town(_streets, _paint).Build(Plan);
        SetLight(_light);
    }

    public void ChangeTime(bool evening, bool instant = false)
    {
        Evening = evening;
        if (instant) SetLight(evening ? 1 : 0);
        SetProcess(!instant);
    }

    public override void _Process(double delta)
    {
        float target = Evening ? 1 : 0;
        SetLight(MoveToward(_light, target, (float)delta * .58f));
        if (_light == target) SetProcess(false);
    }

    private void SetLight(float t)
    {
        _light = t;
        var dir = new Vector3(.47f, Lerp(.65f, .11f, t), .68f).Normalized();
        _sun.LookAt(-dir, Vector3.Up);
        _sun.LightEnergy = Lerp(2.35f, .72f, t);
        _sun.LightColor = new Color("fff1d5").Lerp(new Color("ff9870"), t);
        _air.AmbientLightEnergy = Lerp(.66f, .44f, t);
        _air.AmbientLightColor = new Color("cfdef8").Lerp(new Color("a6b5ed"), t);
        _air.FogLightColor = new Color("a4cce3").Lerp(new Color("ff9d7e"), t);
        _air.FogLightEnergy = Lerp(.7f, .59f, t);
        _paint.SetShaderParameter("dusk", t);
        _sky.SetShaderParameter("dusk", t);
        _sea.SetShaderParameter("dusk", t);
        _sky.SetShaderParameter("sun_dir", dir);
        _sea.SetShaderParameter("sun_dir", dir);
        foreach (var lamp in GetTree().GetNodesInGroup("Lanterns"))
        {
            if (lamp is not OmniLight3D light) continue;
            light.Visible = t > .4f;
            light.LightEnergy = 2.8f * SmoothStep(.4f, 1, t);
        }
    }
}
