using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void Hills()
    {
        using var noise = new FastNoiseLite { Seed = 347, Frequency = .0026f, FractalOctaves = 5 };
        Vector3 Peak(int i, int j)
        {
            float a = .33f + (Tau - .66f) * i / 420;
            float r = 487 / Max(Abs(Sin(a)), Abs(Cos(a))) + j * 11;
            var p = Polar(a, r);
            float h = 85 + 86 * noise.GetNoise2D(p.X, p.Z) + 23 * Sin(6 * a) + 8 * noise.GetNoise2D(p.X * 6, p.Z * 6);
            p.Y = -8 + h * SmoothStep(0, 18, j) * (1 - SmoothStep(23, 32, j)) * SmoothStep(0, 28, Min(i, 420 - i));
            return p;
        }
        for (int i = 0; i < 420; i++)
            for (int j = 0; j < 32; j++)
            {
                var a = Peak(i,j); var b = Peak(i+1,j); var c = Peak(i+1,j+1); var d = Peak(i,j+1);
                var tint = C("445c48").Lerp(C("807c70"), SmoothStep(55, 130, a.Y));
                Face(a, d, b, tint); Face(b, d, c, tint);
            }
        Flush("Riviera", false);
    }

    private void Harbour()
    {
        foreach (int s in Signs)
        {
            At(70.46f * s, 0, 0, s * Half, () => Promenade(64.6f, false));
            At(0, 0, 64.51f * s, s == 1 ? 0 : Pi, () => Promenade(70.4f, s == 1));
        }
        for (int k = -3; k <= 3; k++)
        {
            if (k != 0 && k != 1) At(k * 13, 0, 73 + Pick(4), Rand(-.44f, .44f), () => Sailboat());
            At(-80, 0, k * 16, Half + Rand(-.4f, .4f), () => Sailboat());
        }
        Flush("Marina");
        At(0, 0, 64.5f, 0, () =>
        {
            Box(0, -.32f, 11, 5.3f, .64f, 22, Walnut, true);
            Solid(0, -1, 30, 21.8f, 2, 16.45f);
            for (int i = 0; i < 88; i++) Box(0, .074f, .125f + i * .25f, 5.26f, .071f, .236f, Tone(Wood, Rand(.9f, 1.14f)));
            foreach (int s in Signs)
            {
                At(2.49f * s, 0, 11, Half, () => Rail(22));
                for (int k = 0; k < 6; k++)
                {
                    Post(2.45f * s, -.37f, k * 4, .21f, 3.56f, Walnut);
                    if (k % 2 == 1) Lamp(2.43f * s, k * 4);
                }
                Box(6.75f * s, -.92f, 25.8f, 8.25f, 2, 7.9f, C("ae8970", 5));
                At(s * 6.61f, 0, 22, 0, () => Rail(8.25f));
                At(s * 10.7f, 0, 30, Half, () => Rail(16));
                At(s * 6.64f, 0, 29.2f, Half, () => Bench());
            }
            Box(0, -.97f, 30, 21.8f, 2.04f, 16.45f, C("bab09c", 1));
            At(0, 0, 38, 0, () => Rail(21.5f));
            At(0, 0, 30, 0, Lighthouse);
            foreach (int s in Signs)
            {
                Lamp(s * 9, 36.5f);
                At(s * 6.8f, 0, 35.3f, Pi, () => CafeTable(true));
                for (int k = 0; k < 9; k++) Oval(11.6f * s, -1.1f, 22 + k * 2, Rand(1.1f, 2), Rand(.98f, 2), 1.75f, C("8f806e"), 6, 4, .22f);
            }
        });
        Flush("Breakwater");
    }

    private void Promenade(float length, bool pier)
    {
        float gap = pier ? 2.55f : 6;
        foreach (int s in Signs) At((length + gap) / 2 * s, 0, 0, 0, () => Rail(length - gap));
        for (int k = -4; k <= 4; k++)
        {
            float x = k * 14;
            if (k == 0) continue;
            Lamp(x + 2, -.79f);
            if (k % 3 == 0) At(x + 2.82f, 0, -1.5f, .22f, () => Bicycle(Jade));
            else if (k % 2 == 0) At(x + .52f, 0, 0, 0, Lifebuoy);
            At(x - 1.79f, 0, -1.16f, 0, Bench);
            At(x + 5.5f, 0, -1.13f, 0, () => FlowerBox(2.72f));
            if (k % 2 == 0) Palm(x, -4.6f, 6.5f);
            else Tree(x, -4.68f, 6.7f);
        }
        Flush("Lungomare");
    }

    private void Lighthouse()
    {
        Post(0, .32f, 0, 3.91f, .57f, Stone, 24);
        foreach (int s in Signs) At(0, 0, 0, s * Pi / 4, () => Solid(0, 6, 0, 5.68f, 12, 5.68f));
        for (int i = 0; i < 5; i++) Post(0, 1.84f + 2.54f * i, 0, 3.4f - i * .27f, 2.56f, i % 2 == 0 ? Cream : Red, 24, 3.13f - i * .27f);
        At(0, 0, -3.21f, Pi, () => Door(Jade));
        for (int i = 0; i < 3; i++)
        {
            float y = 5.14f + i * 3.42f;
            Box(0, y, -(3.4f - y * .106f), .82f, 1.28f, .3f, Iron);
            Box(0, y, -(3.58f - y * .106f), .57f, .98f, .1f, Glass);
        }
        Post(0, 13.55f, 0, 2.2f, .72f, Cream, 24, 3.23f);
        Post(0, 14, 0, 3.28f, .21f, Iron, 24);
        Post(0, 15.16f, 0, 1.83f, 2.38f, Bulb, 16);
        for (int i = 0; i < 24; i++)
        {
            float a = i * Tau / 24;
            Rod(Polar(a, 3.11f, 14), Polar(a, 3.11f, 15.16f), .044f, Iron);
            Rod(Polar(a, 3.11f, 15.16f), Polar(a + Tau / 24, 3.11f, 15.16f), .065f, Iron);
            if (i % 2 == 0) Rod(Polar(a, 1.84f, 14), Polar(a, 1.84f, 16.36f), .088f, Iron);
        }
        Post(0, 16.31f, 0, 2.29f, .22f, Iron, 24);
        Post(0, 17, 0, 2.34f, 1.31f, Red, 24, .32f);
        Post(0, 18.15f, 0, .12f, 1.27f, Iron);
        Oval(0, 18.8f, 0, .21f, .21f, .21f, Gold);
    }

    private void Sailboat()
    {
        var stripe = One(Red, Jade, Iron);
        Taper(0, -.8f, 0, 1.69f, 1.08f, 6.7f, 3, 8.4f, Cream);
        Box(0, -.36f, 0, 2.99f, .18f, 8.4f, stripe);
        Box(0, -.22f, 0, 3, .11f, 8.41f, Wood);
        Taper(0, .05f, -1.23f, 2.22f, .71f, 2.83f, 1.86f, 2.41f, Cream);
        Box(0, .34f, -1.23f, 2, .32f, 2.61f, Glass);
        Box(0, .55f, -1.23f, 2.12f, .13f, 2.71f, Cream);
        Post(0, 4.43f, 0, .075f, 9.32f, Walnut);
        foreach (int s in Signs)
        {
            Rod(V(0, 8.38f, 0), V(0, 0, 4 * s), .026f, Iron);
            Rod(V(0, 8.38f, 0), V(1.43f * s, 0, -1.3f), .022f, Iron);
            Box(1.53f * s, -.08f, 0, .11f, .17f, 8.39f, Walnut);
            for (int j = -2; j <= 2; j++) Oval(1.64f * s, -.42f, j * 1.4f, .16f, .49f, .15f, Cream);
        }
        Rod(V(0, 1.3f, 0), V(0, 1.3f, -3.35f), .19f, stripe);
        Box(.47f, 8.72f, 0, .94f, .46f, .04f, stripe);
    }
}
