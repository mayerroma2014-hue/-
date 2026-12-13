using Godot;
using System;
using static Godot.Mathf;

public partial class Soundscape : Node
{
    private readonly Random _rng = new(829);
    private readonly AudioStreamPlayer _waves = new();
    private readonly AudioStreamPlayer _steps = new();
    private Node3D _walker = null!;

    public override void _Ready()
    {
        Name = "Soundscape";
        _walker = GetParent().GetNode<Node3D>("Walker");
        AddChild(_waves); AddChild(_steps);
        float surf = 0, splash = 0;
        _waves.Stream = Sound(12, t =>
        {
            surf = .963f * surf + .037f * Noise();
            float swell = .61f + .26f * Sin(t * Tau / 6) + .12f * Sin(t * Tau / 4);
            return surf * swell * 1.66f;
        }, true);
        _waves.VolumeDb = -32;
        _waves.Play();
        var fountain = new AudioStreamPlayer3D
        {
            Position = new(0, 1.6f, 1.6f),
            MaxDistance = 19,
            UnitSize = 4,
            VolumeDb = -20,
            Stream = Sound(5, t =>
            {
                splash = splash * .44f + .56f * Noise();
                return .46f * splash * (.88f + .1f * Sin(t * Tau));
            }, true)
        };
        AddChild(fountain);
        fountain.Play();
        _steps.Stream = Sound(.24f, t =>
        {
            float heel = Sin(Tau * t * 108) * Exp(-t * 39);
            float scuff = Noise() * Exp(-Abs(t - .058f) * 34);
            return (.7f * heel + .31f * scuff) * Min(t * 500, 1);
        });
        _steps.VolumeDb = -21;
    }

    public override void _ExitTree()
    {
        foreach (var player in GetChildren())
        {
            if (player is AudioStreamPlayer3D spatial) spatial.Stop();
            if (player is AudioStreamPlayer flat) flat.Stop();
        }
    }

    private float Noise() => _rng.NextSingle() * 2 - 1;
    public void Footstep(bool wood)
    {
        _steps.PitchScale = (wood ? .76f : 1.09f) + Noise() * .08f;
        _steps.Play();
    }

    public override void _Process(double delta)
    {
        var p = _walker.Position;
        float x = Abs(p.X);
        float shore = x < 95 && p.Z > -85 ? Max(0, Min(71 - x, 65 - Abs(p.Z))) :
            new Vector2(Max(0, x - 95), Max(0, -85 - p.Z)).Length();
        float cape = p.X < 0 ? CityPlan.WestPoint : CityPlan.EastPoint;
        float beach = Max(CityPlan.Front - p.Z, x < CityPlan.Cape ? 0 : Min(x - CityPlan.Cape, cape - p.Z));
        shore = Min(shore, Min(Min(CityPlan.Edge - x, p.Z - CityPlan.North), beach));
        _waves.VolumeDb = -34 + 26 * (1 - SmoothStep(0, 32, shore));
    }

    private static AudioStreamWav Sound(float seconds, Func<float, float> sample, bool loop = false)
    {
        const int rate = 22050;
        int count = (int)(seconds * rate);
        byte[] data = new byte[count * 2];
        for (int i = 0; i < count; i++)
        {
            short value = (short)(Clamp(sample((float)i / rate), -1, 1) * short.MaxValue);
            data[i * 2] = (byte)value;
            data[i * 2 + 1] = (byte)(value >> 8);
        }
        return new AudioStreamWav
        {
            Data = data,
            MixRate = rate,
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            LoopEnd = count,
            LoopMode = loop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled
        };
    }
}
