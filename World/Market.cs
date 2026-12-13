using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void CafeTable(bool parasol)
    {
        Post(0, .24f, 0, .34f, .15f, Iron);
        Post(0, .55f, 0, .071f, .75f, Iron);
        Post(0, .91f, 0, .6f, .111f, Wood, 16);
        Post(0, .98f, 0, .611f, .051f, Cream, 16);
        Solid(0, .51f, 0, 1.08f, 1, 1.08f);
        var cloth = One(Red, Jade, C("f29e26"));
        foreach (int s in Signs)
        {
            At(0, 0, s * 1.02f, s > 0 ? Pi : 0, () =>
            {
                foreach (int a in Signs)
                    foreach (int b in Signs) Rod(V(a * .26f, .08f, b * .25f), V(a * .2f, .55f, b * .19f), .036f, Walnut);
                Box(0, .55f, 0, .55f, .12f, .54f, cloth);
                Box(0, .84f, -.26f, .53f, .52f, .065f, Wood);
                Box(0, .91f, -.216f, .44f, .24f, .055f, cloth);
                Solid(0, .57f, 0, .57f, 1.07f, .58f);
                Post(0, 1.025f, .64f, .16f, .025f, Stone);
                Post(0, 1.1f, .64f, .078f, .132f, Cream, 10, .1f);
                Post(0, 1.17f, .64f, .081f, .012f, Walnut);
            });
        }
        if (!parasol) return;
        Post(0, 2, 0, .053f, 2.21f, Walnut);
        Oval(0, 3.28f, 0, .107f, .16f, .105f, Gold);
        for (int i = 0; i < 14; i++)
        {
            var a = Polar(Tau * i / 14, 1.94f, 2.47f); var b = Polar(Tau * (i + 1) / 14, 1.94f, 2.47f);
            var c = V(0, 3.27f, 0);
            Color tone = i % 2 == 0 ? Cream : cloth;
            Face(a, b, c, tone); Face(a, c, b, tone);
            var down = Vector3.Down * .173f;
            Face(a, a + down, b + down, tone, b); Face(b, b + down, a + down, tone, a);
            Rod(a, c, .021f, Walnut, 4);
        }
    }

    private void Garland(float span, float height)
    {
        Vector3 Point(float t) => V(span * (t - .5f), height - 1.37f * Sin(t * Pi), 0);
        int count = CeilToInt(span / .66f);
        Lantern(Point(.5f) - Vector3.Up * .66f, 7.2f, "ffb666");
        for (int i = 0; i < count; i++)
        {
            var a = Point((i + .08f) / count); var b = Point((i + .92f) / count);
            var c = (a + b) / 2 + V(0, -.68f, Rand(-.24f, .25f));
            var swatch = One(Red, Cream, Gold, Jade, C("438db9"));
            Rod(Point((float)i / count), Point((float)(i + 1) / count), .021f, Iron, 4);
            Face(a, b, c, swatch); Face(c, b, a, swatch);
            Oval(a.X, a.Y - .08f, 0, .064f, .091f, .064f, Bulb, 6, 3);
        }
    }

    private void MenuBoard()
    {
        Box(0, .81f, 0, .8f, 1.07f, .11f, Wood);
        Box(0, .81f, .06f, .69f, .91f, .051f, Iron);
        Label("MENU", 0, 1.03f, .092f, .13f, Cream, 16);
        for (int i = 0; i < 4; i++) Box(0, .84f - .093f * i, .09f, Rand(.24f, .54f), .023f, .016f, Cream);
        foreach (int s in Signs)
        {
            Rod(V(s * .38f, .08f, -.45f), V(s * .38f, 1.44f, 0), .045f, Walnut);
            Rod(V(s * .38f, .08f, .11f), V(s * .38f, 1.44f, 0), .045f, Walnut);
        }
        Solid(0, .64f, 0, .77f, 1.28f, .48f);
    }

    private void Stall(int index)
    {
        Color paint = index switch { 0 => Red, 1 => Jade, _ => Gold };
        Box(0, .6f, 0, 3.92f, 1.02f, 1.57f, Wood, true);
        Box(0, 1.12f, 0, 4.23f, .15f, 1.72f, Walnut);
        for (int k = -6; k <= 6; k++) Box(k * .29f, .63f, .82f, .278f, .84f, .06f, k % 2 == 0 ? Cream : paint);
        foreach (int s in Signs)
            foreach (int k in Signs) Post(1.84f * s, 1.51f, .66f * k, .076f, 2.82f, Walnut);
        foreach (int k in Signs) At(0, 0, 0, k > 0 ? 0 : Pi, () => Awning(4.64f, 3.34f, 1.25f, paint));
        for (int i = -1; i <= 1; i++)
        {
            float x = i * 1.23f;
            Box(x, 1.27f, 0, 1.17f, .22f, 1.33f, Wood);
            Color fruit = ((i + index + 1) % 3) switch { 0 => C("ec4826"), 1 => C("ffb921"), _ => C("91b83f") };
            for (int j = -2; j <= 2; j++)
                for (int k = -2; k <= 2; k++)
                {
                    float a = x + j * .21f, b = k * .24f;
                    Oval(a, Rand(1.4f, 1.48f), b, .132f, .132f, .134f, fruit, 6, 4);
                    if (k == 0) Oval(a, 1.63f, b, .13f, .13f, .13f, fruit, 6, 4);
                }
            Box(x, 1.39f, .68f, .55f, .34f, .05f, Iron);
            Label($"{i + 3} €", x, 1.39f, .72f, .16f, Cream, 17);
        }
    }
}
