using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void Esplanade(float length, bool cathedral)
    {
        var trim = C("80604c", 2);
        Box(0, .026f, 0, 16, .052f, length, C("c8b49c", 1));
        Box(0, .055f, 0, 7.8f, .014f, length, C("ae9180", 18));
        foreach (int s in Signs)
        {
            Box(s * 3.76f, .063f, 0, .25f, .019f, length, trim);
            Box(s * 3.31f, .063f, 0, .44f, .018f, length, C("ecd4b0", 19));
            Box(s * 3, .064f, 0, .091f, .02f, length, trim);
        }
        int count = FloorToInt(length / 16);
        for (int i = 0; i < count; i++)
        {
            float z = length * ((i + .5f) / count - .5f);
            At(0, 0, z, 0, () =>
            {
                foreach (int side in Signs)
                {
                    float x = 5.58f * side;
                    if (cathedral) Cypress(x, -2.16f, Rand(8, 11));
                    else if (i % 3 == 0) Palm(x, -2.16f, Rand(6.6f, 8.9f));
                    else Tree(x, -2.16f, Rand(7.5f, 9.8f), i % 5 == 1);
                    At(x, 0, -2.17f, Half, FlowerBed);
                    StreetLamp(x, 3.37f);
                    if (i % 3 == (side > 0 ? 1 : 2)) At(x, 0, 1.36f, 0, () => Bistro(true));
                    else Seat(x, 1.38f, -side * Half);
                    if (i % 3 != 2) At(x, 0, 3.37f, side < 0 ? 0 : Pi, () => Repeat("Pennant", 167, Pennant));
                }
                if (i % 2 == 0) At(0, 0, 3.37f, 0, () => Festoon(11.16f, 3.64f, .76f));
            });
            if (i % 4 == 3) Flush("Passeggiata");
        }
        Flush("Passeggiata");
    }

    private void FlowerBed()
    {
        Repeat("RoseBed" + Pick(3), 173, () =>
        {
            Box(0, .29f, 0, 3.78f, .52f, 1.63f, Stone);
            Box(0, .53f, 0, 3.89f, .13f, 1.73f, Cream);
            Box(0, .61f, 0, 3.66f, .058f, 1.49f, C("534032"));
            var flower = One(C("e13a59"), C("f78539"), Cream);
            for (int i = -5; i <= 5; i++) foreach (int s in Signs)
            {
                float h = Rand(.77f, .98f), x = i * .322f;
                Oval(x, h, s * .41f, .46f, .41f, .46f, Tone(C("57823f", 16), Rand(.72f, 1.19f)), 6, 4, .32f);
                for (int k = -1; k <= 1; k++)
                    Oval(x + k * .14f, h + Rand(.18f, .45f), s * Rand(.27f, .72f), .136f, .14f, .134f, flower, 5, 3, .34f);
            }
        });
        Solid(0, .55f, 0, 3.82f, 1.03f, 1.75f);
    }

    private void Pennant()
    {
        Box(.57f, 3.56f, 0, 1.24f, .051f, .052f, Iron);
        Oval(1.19f, 3.56f, 0, .075f, .075f, .075f, Gold);
        Box(.72f, 2.9f, 0, .73f, 1.31f, .029f, Jade);
        foreach (int s in Signs)
        {
            float z = s * .026f;
            Box(.72f, 2.38f, z, .72f, .046f, .02f, Gold);
            Rod(V(.72f, 3.09f, 0), V(.72f, 3.09f, z), .189f, Gold, 16);
            for (int k = 0; k < 3; k++) Box(.72f, 2.55f + k * .099f, z, .51f - k * .13f, .039f, .022f, Cream);
        }
    }

    private void Festoon(float span, float height, float sag)
    {
        int count = CeilToInt(span / .66f);
        Vector3 Point(int i) => V(span * (i / (float)count - .5f), height - sag * Sin(i * Pi / count), 0);
        for (int i = 1; i <= count; i++)
        {
            var p = Point(i);
            Rod(Point(i - 1), p, .019f, Iron, 4);
            if (i != count) Oval(p.X, p.Y - .086f, p.Z, .074f, .102f, .074f, Bulb, 6, 4);
        }
    }

    private void Boulevard(float length)
    {
        Box(0, .016f, 0, 16, .032f, length, C("b9b2a9", 1));
        Box(0, .034f, 0, 8.6f, .018f, length, C("625e59", 17));
        foreach (int s in Signs)
        {
            Box(s * 4.28f, .059f, 0, .27f, .118f, length, Stone);
            Box(s * 3.87f, .046f, 0, .12f, .01f, length, C("dfd3b9"));
        }
        for (int i = -25; i <= 25; i++)
        {
            float z = 16 * i;
            if (i % 5 == 0)
            {
                for (int k = -4; k <= 4; k++) Box(k * .92f, .05f, z, .47f, .014f, 3.36f, C("f1e4ca"));
                continue;
            }
            foreach (int s in Signs)
            {
                Box(0, .048f, z + s * 4, .124f, .011f, 3.4f, C("e2d3b7"));
                float x = 5.88f * s;
                if (z > 84 && z < 310) Palm(x, z, Rand(7.1f, 11));
                else Tree(x, z, Rand(7.9f, 11.5f), Pick(9) == 0);
                At(x, 0, z, Half, FlowerBed);
                if (i % 2 == 0) StreetLamp(x, z + 3.5f);
                else Seat(x, z + 4, -s * Half);
            }
            if (i % 5 == 4) Flush("Corso");
        }
    }

    private void Alley(float width, float court, District zone)
    {
        if (court > 5.4f)
        {
            At(0, 0, 0, Half, Pergola);
            return;
        }
        foreach (int s in Signs)
        {
            float x = s * (width / 2 - 6.46f);
            At(x, 0, 0, Half * s, () =>
            {
                Arch(court * 2 + .47f, 3.23f, 1.83f, C("ddac80", 3));
                float roof = court + 3.44f;
                Box(0, roof, 0, 2 * court + .51f, .25f, 2.17f, Cream);
                Taper(0, roof + .59f, 0, 2 * court + .61f, 1, 2.47f, 2 * court + .61f, .15f, C("ae5531", 4));
                At(0, roof - .25f, 1.27f, 0, () => Repeat("Cascades", 147, Cascades, V(court / 2.62f, 1, 1)));
                Lantern(V(0, 3.4f, 0), 7, "ffc680");
            });
        }
        Nearby(() =>
        {
            int count = Max(2, FloorToInt((width - 16) / 8));
            for (int i = 0; i < count; i++)
            {
                float x = (width - 16) * ((i + .5f) / count - .5f);
                At(x, 0, 0, Half, () =>
                {
                    if (zone == District.Marina || i % 3 == 1) Garland(2 * court, 6.4f);
                    else Festoon(court * 2, 5.33f, 1.06f);
                });
            }
        });
    }

    private void Cascades()
    {
        for (int i = -9; i <= 9; i++) Flowers(V(i * .27f, Rand(-.35f, .08f), 0), Rand(.3f, .53f));
    }

    private void Pergola()
    {
        Repeat("Pergola", 232, () =>
        {
            foreach (int s in Signs)
            {
                foreach (int t in Signs)
                {
                    float x = s * 1.68f, z = t * 2.34f;
                    Box(x, .51f, z, .64f, 1, .64f, Stone);
                    Post(x, 2.39f, z, .223f, 2.88f, Cream, 10, .179f);
                    Box(x, 3.77f, z, .58f, .33f, .58f, Stone);
                }
                Box(1.68f * s, 3.99f, 0, .27f, .31f, 5.39f, Walnut);
                for (int i = -6; i <= 6; i++) Flowers(V(1.72f * s, 4 + Rand(-.71f, .2f), i * .406f), Rand(.47f, .73f));
            }
            for (int i = -6; i <= 6; i++) Box(0, 4.21f, i * .42f, 4.8f, .19f, .17f, Wood);
        });
        foreach (int s in Signs) foreach (int t in Signs) Solid(s * 1.68f, 1.93f, t * 2.34f, .65f, 3.86f, .65f);
    }
}
