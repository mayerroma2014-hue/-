using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void SmallCraft()
    {
        foreach (int side in Signs)
        {
            for (int i = 0; i < 9; i++)
                At(side * (13 + i * 8.31f), 0, -78.22f, Pi + Rand(-.16f, .16f), Sailboat);
            for (int i = 0; i < 11; i++)
            {
                float x = side * (104 + 12.8f * i);
                if (x > 151 && x < 194) continue;
                At(x, 0, 92.7f, Rand(-.24f, .24f), Sailboat);
                foreach (int s in Signs) Post(x + s * 2.65f, -.46f, 89, .156f, 2.52f, Walnut);
            }
            for (int j = 1; j <= 4; j++) At(87, 0, j * 14.3f * side, Half + Rand(-.13f, .13f), Sailboat);
            for (int j = 0; j < 8; j++) At(side * 243, 0, 101 + j * 8.45f, -side * Half + Rand(-.17f, .17f), Sailboat);
        }
    }

    private void PleasurePier()
    {
        Box(0, -.69f, 32, 19, 1.38f, 64, Walnut, true);
        Box(0, -.38f, -2.56f, 19, .94f, 5.12f, C("b6afa3", 1));
        for (int i = 0; i < 200; i++)
            Box(0, .051f, (i + .5f) * .32f, 19, .101f, .306f, Tone(C("b37a54", 6), Rand(.87f, 1.12f)));
        foreach (int s in Signs)
        {
            At(9.31f * s, 0, 32, Half, () => Rail(64));
            for (int i = 0; i < 9; i++)
            {
                float z = 8 * i;
                Post(s * 9.22f, -.52f, z, .37f, 3.68f, Walnut);
                if (i % 2 == 0) StreetLamp(s * 8.6f, z + (i == 8 ? -1 : 1));
                else Seat(8.23f * s, z, -Half * s);
            }
            for (int i = 0; i < 3; i++) At(s * 5.7f, 0, i * 5.42f + 3.6f, Half, () => Bistro(true));
            At(s * 5.35f, 0, 59.1f, Half, FlowerBed);
        }
        At(0, 0, 63.81f, 0, () => Rail(18.62f));
        At(0, 0, 37, Half, ObservationWheel);
        Flush("Molo");
    }

    private void ObservationWheel()
    {
        const float radius = 23.4f, hub = 27.6f;
        const int cars = 24;
        var steel = C("ede3cd");
        var enamel = C("23716e");
        Vector3 Rim(float i, float r, float z) => V(r * Sin(i * Tau / cars), r * Cos(i * Tau / cars), z);
        foreach (int s in Signs)
        {
            var axis = V(0, hub, s * 2.36f);
            foreach (int t in Signs)
            {
                var foot = V(t * 10.7f, .8f, s * 4.81f);
                Box(foot.X, .81f, foot.Z, 3.23f, 1.56f, 3.46f, Stone, true);
                Rod(foot, axis, .92f, steel, 12, .62f);
                Rod(foot, foot.Lerp(axis, .23f), .98f, enamel, 12, .93f);
                Solid(foot.X - .36f * t, 1.25f, foot.Z, 2.45f, 2.5f, 2.32f);
            }
            Rod(V(-7.42f, 9.1f, s * 4.06f), V(7.42f, 9.1f, s * 4.06f), .35f, steel);
            Rod(axis, axis + V(0, 0, 1.15f * s), 2.43f, enamel, 32);
            Rod(axis, axis + V(0, 0, 1.24f * s), 1.87f, Gold, 32);
            Rod(axis, axis + V(0, 0, 1.29f * s), 1.46f, Bulb, 32);
        }
        Rod(V(0, hub, -2.52f), V(0, hub, 2.52f), 1.67f, steel, 24);
        var rotor = new PierWheel { Name = "Ruota", Transform = Frame.TranslatedLocal(V(0, hub, 0)) };
        rotor.Mesh = Model("Rotor", () =>
        {
            for (int i = 0; i < cars; i++)
            {
                Rod(Rim(i, radius, -1.89f), Rim(i, radius, 1.89f), .135f, steel);
                foreach (int s in Signs)
                {
                    var axle = V(0, 0, s * 2.36f);
                    float z = s * 1.8f;
                    Rod(axle, Rim(i, radius - .7f, z), .073f, steel, 5);
                    Rod(axle, Rim(i + 1, radius - .7f, -z), .041f, steel, 4);
                    for (int j = 0; j < 4; j++)
                    {
                        float k = i + .25f * j;
                        var p = Rim(k, radius, z);
                        Rod(p, Rim(k + .25f, radius, z), .142f, steel);
                        Rod(Rim(k, radius - .86f, z), Rim(k + .25f, radius - .86f, z), .083f, enamel);
                        Rod(p, Rim(k + .25f, radius - .86f, z), .053f, steel);
                        Oval(p.X, p.Y, z + .16f * s, .152f, .152f, .15f, Bulb);
                    }
                }
            }
        });
        for (int i = 0; i < cars; i++)
        {
            var cabin = Model("Cabin" + i % 2, () =>
            {
                var paint = i % 2 == 0 ? Red : enamel;
                Post(0, -.28f, 0, 1.49f, .56f, paint, 12, .27f);
                Post(0, -1.26f, 0, 1.31f, 1.44f, Glass, 12);
                for (int j = 0; j < 8; j++)
                {
                    var bar = Polar(j * Pi / 4, 1.33f);
                    Post(bar.X, -1.28f, bar.Z, .068f, 1.46f, steel, 6);
                }
                Post(0, -2.36f, 0, 1.09f, .91f, paint, 12, 1.49f);
                Post(0, -1.94f, 0, 1.51f, .15f, steel, 12);
            });
            rotor.Hang(cabin, Rim(i, radius, 0));
        }
        Root.AddChild(rotor);
        Box(0, .67f, 0, 12.47f, 1.23f, 5.45f, C("315c5c"), true);
        Box(0, 1.28f, 0, 12.55f, .18f, 5.52f, Stone);
        foreach (int s in Signs)
        {
            At(0, 0, 2.74f * s, s < 0 ? Pi : 0, () => Label("L U N A   P A R K", 0, .75f, .04f, .46f, Cream));
            At(s * 6.16f, 0, 0, Half, () => Rail(5.4f));
        }
    }
}
