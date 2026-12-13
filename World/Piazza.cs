using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void Piazza()
    {
        At(0, 0, -12.5f, 0, ClockTower);
        Flush("Campanile");
        At(0, 0, 1.6f, 0, () =>
        {
            for (int i = 0; i < 48; i++)
            {
                float a = Tau * i / 48, b = Tau * (i + 1) / 48;
                Face(Polar(a, 5.1f, .106f), Polar(a, 5.48f, .106f), Polar(b, 5.48f, .106f), i % 2 == 0 ? Jade : Red, Polar(b, 5.1f, .106f));
                if (i % 3 == 0)
                {
                    float radius = i % 6 == 0 ? 5 : 4.4f;
                    Face(Polar(a - .17f, 3.12f, .109f), Polar(a, radius, .109f), Polar(a, 3.1f, .109f), Jade);
                    Face(Polar(a, 3.1f, .109f), Polar(a, radius, .109f), Polar(a + .17f, 3.12f, .109f), Wood);
                }
            }
            Fountain();
        });
        foreach (int s in Signs)
        {
            At(s * 13.5f, 0, -12.5f, 0, () =>
            {
                for (int i = 0; i < 2; i++) At(-s * i * 6.5f, 0, 0, 0, () => Arch(6.5f, 3.6f, 4.2f, C("e59c5c", 3)));
                Box(-s * 3.25f, 7, 0, 13, .24f, 4.54f, Cream);
                Box(-s * 3.25f, 7.88f, 0, 13, 1.53f, 4.19f, C("eaa769", 3));
                for (int k = -1; k <= 1; k++)
                {
                    float x = -s * 3.25f + 3.95f * k;
                    foreach (int z in Signs)
                    {
                        Box(x, 7.9f, z * 2.11f, 2.68f, 1.06f, .15f, Cream);
                        Box(x, 7.9f, z * 2.2f, 2.44f, .84f, .08f, Glass);
                        Box(x, 7.9f, z * 2.26f, .12f, .91f, .08f, Stone);
                    }
                }
                Box(-s * 3.25f, 8.73f, 0, 13.4f, .25f, 4.74f, Cream);
                Taper(-s * 3.25f, 9.51f, 0, 13.6f, 1.36f, 4.91f, 10, .15f, C("bd5635", 4));
            });
            for (int i = -1; i <= 1; i++)
            {
                At(s * 13.57f, 0, i * 6 + 2, 0, () => CafeTable(true));
                At(s * 9, 0, i * 6 + 2, -s * Half, Bench);
                Tree(s * 16.5f, 5.2f + 6.2f * i, 7.4f);
            }
            foreach (int k in Signs)
            {
                Lamp((k < 0 ? 6.08f : 7.35f) * s, 1 + k * 7.6f);
                At(11 * s, 0, k == 1 ? 13 : -7, 0, () => FlowerBox(4.8f));
                Cypress(4.96f * s, -8.6f, 6.4f);
            }
            At(s * 17, 0, -6.9f, -s * Half, () => Stall(s > 0 ? 2 : 0));
        }
        for (int k = -1; k <= 1; k++)
        {
            At(k * 4.1f, 0, 16, 0, Bollard);
            At(k * 4.1f, 0, -16.15f, 0, Bollard);
        }
    }

    private void ClockTower()
    {
        Box(0, 8.2f, 0, 7.5f, 16.4f, 6, C("f0ac62", 3), true);
        Box(0, 2.92f, 0, 7.6f, 5.84f, 6.08f, C("e1b88b", 5));
        foreach (float y in new float[] { .53f, 5.6f, 10.4f, 15.96f })
        {
            Box(0, y, 0, 8, .42f, 6.42f, Stone);
            Box(0, y + .25f, 0, 8.24f, .14f, 6.67f, Cream);
        }
        foreach (int s in Signs)
        {
            foreach (int k in Signs) Box(3.56f * s, 10.9f, 2.89f * k, .62f, 10, .53f, Cream);
            At(0, 0, s * 3, s < 0 ? Pi : 0, () =>
            {
                for (int i = -1; i <= 1; i++)
                {
                    At(i * 2.13f, 7.91f, 0, 0, () => Window(Jade, false, 0));
                    At(i * 2.13f, 13.05f, 0, 0, () => Window(Jade, false, 0));
                }
                Box(0, 1.86f, .21f, 3.22f, 3.7f, .47f, Cream);
                Solid(0, 1.73f, .32f, 3.66f, 3.46f, .67f);
                Box(0, 1.73f, .49f, 2.75f, 3.46f, .23f, Walnut);
                for (int i = -6; i <= 6; i++) Box(i * .2f, 1.76f, .64f, .187f, 3.29f, .08f, Wood);
                foreach (int k in Signs) Post(k * 1.61f, 2.02f, .44f, .22f, 4.04f, Stone);
                Box(0, 4.1f, .41f, 3.86f, .49f, .9f, Cream);
                Box(0, 4.84f, .12f, 4.73f, .73f, .18f, Jade);
                Label("B E L V E D E R E", 0, 4.84f, .23f, .32f, Cream);
                foreach (int k in Signs) Oval(.23f * k, 1.38f, .73f, .087f, .12f, .1f, Gold);
            });
        }
        Taper(0, 16.49f, 0, 8, .49f, 6.3f, 9.2f, 8.5f, Stone);
        Box(0, 16.67f, 0, 9.5f, .26f, 8.75f, Cream, true);
        Box(0, 19.56f, 0, 5, 5.6f, 4.94f, C("f6ca80", 3), true);
        foreach (int side in Signs)
        {
            At(0, 16.8f, 4.26f * side, 0, () => Rail(9.2f));
            At(4.64f * side, 16.8f, 0, Half, () => Rail(8.56f));
        }
        for (int i = 0; i < 4; i++) At(0, 20, 0, i * Half, () =>
        {
            foreach (int s in Signs) Box(s * 2.28f, -.39f, 2.45f, .48f, 5.65f, .49f, Cream);
            Rod(V(0, 0, 2.4f), V(0, 0, 2.78f), 1.99f, Iron, 48);
            Rod(V(0, 0, 2.78f), V(0, 0, 2.86f), 1.83f, Gold, 48);
            Rod(V(0, 0, 2.86f), V(0, 0, 2.91f), 1.69f, Cream, 48);
            for (int j = 0; j < 12; j++)
            {
                float angle = j * Tau / 12;
                var axis = V(Sin(angle), Cos(angle), 0);
                Rod(V(0, 0, 2.94f) + axis * 1.31f, V(0, 0, 2.94f) + axis * 1.58f, .062f, Iron, 6);
            }
            Rod(V(0, 0, 3), V(-.89f, .44f, 3), .098f, Iron);
            Rod(V(0, 0, 3), V(.94f, .97f, 3), .069f, Iron);
            Oval(0, 0, 3, .16f, .16f, .1f, Gold);
        });
        Box(0, 22.33f, 0, 5.65f, .41f, 5.65f, Cream);
        Box(0, 22.65f, 0, 6.08f, .26f, 6.08f, Iron);
        Post(0, 22.89f, 0, 3, .34f, Jade, 24);
        Oval(0, 23, 0, 2.91f, 3.45f, 2.91f, Jade, 20, 12);
        for (int i = 0; i < 10; i++)
        {
            float angle = i * Tau / 10;
            for (int j = 0; j < 6; j++)
            {
                Vector3 Point(float t) => Polar(angle, 2.935f * Cos(t), 23 + 3.48f * Sin(t));
                Rod(Point(j * Half / 6), Point((j + 1) * Half / 6), .065f, Gold);
            }
        }
        Post(0, 26.93f, 0, .46f, 1.45f, Jade, 10, .14f);
        Oval(0, 27.64f, 0, .32f, .32f, .32f, Gold);
        Post(0, 28.55f, 0, .063f, 1.72f, Gold);
        Box(.84f, 28.82f, 0, 1.68f, .87f, .08f, Red);
    }

    private void Arch(float width, float spring, float depth, Color stucco)
    {
        float r = width / 2 - .74f, top = spring + r + .72f;
        foreach (int s in Signs)
        {
            float x = s * (width / 2 - .37f);
            Box(x, spring / 2, 0, .74f, spring, depth, C("e6cbac", 5), true);
            Box(x, .44f, 0, 1.04f, .81f, depth + .24f, Stone);
            Box(x, spring, 0, 1.1f, .32f, depth + .32f, Cream);
        }
        foreach (int s in Signs) Box(s * (width / 2 - .37f), spring + (top - spring) / 2, 0, .74f, top - spring, depth, stucco);
        float z = depth / 2;
        Face(V(-r, top, z), V(r, top, z), V(r, top, -z), stucco, V(-r, top, -z));
        for (int i = 0; i < 20; i++)
        {
            float angle = i * Pi / 20, next = (i + 1) * Pi / 20;
            Vector3 Point(float a, float radius, float offset) => V(Cos(a) * radius, spring + Sin(a) * radius, offset);
            var a = Point(angle, r, z); var b = Point(next, r, z);
            var c = Point(next, r, -z); var d = Point(angle, r, -z);
            Face(a, b, c, Stone, d);
            foreach (int s in Signs)
            {
                var p = Point(angle, r, z * s); var q = Point(next, r, z * s);
                var up = V(p.X, top, z * s); var end = V(q.X, top, z * s);
                if (s == 1) Face(p, up, end, stucco, q); else Face(q, end, up, stucco, p);
                var u = Point(angle, r, (z + .084f) * s); var v = Point(next, r, (z + .084f) * s);
                var m = Point(angle, r + .42f, (z + .084f) * s); var n = Point(next, r + .42f, (z + .084f) * s);
                var trim = i % 2 == 0 ? Stone : Cream;
                if (s == 1) Face(u, m, n, trim, v); else Face(v, n, m, trim, u);
            }
        }
    }

    private void Fountain()
    {
        Lantern(V(0, 1.6f, 1.1f), 5.4f, "74deff");
        Post(0, .23f, 0, 3.14f, .26f, Stone, 32);
        Post(0, .51f, 0, 2.93f, .55f, Cream, 32);
        Post(0, .8f, 0, 2.7f, .05f, Water, 32);
        for (int j = 0; j < 32; j++) Rod(Polar(j * Tau / 32, 2.87f, .79f), Polar((j + 1) * Tau / 32, 2.87f, .79f), .16f, Stone, 8);
        foreach (int s in Signs) At(0, 0, 0, s * .785f, () => Solid(0, .52f, 0, 4.93f, 1, 4.93f));
        Post(0, 1.16f, 0, .72f, .9f, Cream, 16, .34f);
        Post(0, 1.82f, 0, .47f, .55f, Stone, 24, 1.55f);
        Post(0, 2.13f, 0, 1.55f, .14f, Cream, 24);
        Post(0, 2.22f, 0, 1.48f, .07f, Water, 24);
        Post(0, 2.54f, 0, .4f, .73f, Cream, 16, .24f);
        Post(0, 3, 0, .22f, .32f, Stone, 24, .85f);
        Post(0, 3.19f, 0, .84f, .1f, Water, 24);
        Oval(0, 3.53f, 0, .28f, .37f, .28f, Gold);
        for (int i = 0; i < 12; i++)
            for (int j = 0; j < 10; j++)
            {
                Vector3 Jet(float t) => Polar(i * Tau / 12, 1.42f + 1.06f * t, 2.22f + 1.04f * t - 2.44f * t * t);
                Vector3 Spray(float t) => Polar(i * Tau / 12, .13f + 1.07f * t, 3.5f + 1.29f * t - 2.54f * t * t);
                Rod(Jet(j * .1f), Jet((j + 1) * .1f), .048f, Water, 5);
                Rod(Spray(j * .1f), Spray((j + 1) * .1f), .028f, Water, 4);
            }
    }
}
