using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void Lamp(float x, float z)
    {
        Solid(x, 2, z, .34f, 4, .34f);
        Post(x, .23f, z, .29f, .41f, Iron);
        Post(x, .79f, z, .19f, .88f, Iron, 8, .12f);
        Post(x, 2.32f, z, .09f, 2.82f, Iron, 8, .062f);
        foreach (float y in new float[] { .44f, 1.24f, 3.41f }) Post(x, y, z, .148f, .103f, Gold);
        Post(x, 3.68f, z, .12f, .31f, Iron, 8, .32f);
        Taper(x, 4.16f, z, .42f, .71f, .42f, .63f, .63f, Bulb);
        foreach (int a in Signs)
            foreach (int b in Signs) Rod(V(x + .21f * a, 3.8f, z + .21f * b), V(x + .32f * a, 4.53f, z + .32f * b), .035f, Iron);
        Taper(x, 4.67f, z, .86f, .37f, .86f, .19f, .19f, Iron);
        Oval(x, 4.92f, z, .092f, .13f, .092f, Gold);
        Lantern(V(x, 4.17f, z), 8.6f, "ffbb76");
    }

    private void Lantern(Vector3 p, float range, string tint)
    {
        if (Modelling) return;
        var light = new OmniLight3D
        {
            Position = World(p),
            OmniRange = range,
            OmniAttenuation = 1.17f,
            LightColor = new Color(tint),
            DistanceFadeEnabled = true,
            DistanceFadeBegin = 35,
            DistanceFadeLength = 14,
            Visible = false
        };
        Root.AddChild(light);
        light.AddToGroup("Lanterns");
    }

    private void Bench()
    {
        Solid(0, .57f, 0, 2.31f, .94f, .65f);
        for (int i = 0; i < 4; i++)
        {
            Box(0, .59f, i * .16f - .21f, 2.38f, .08f, .145f, Wood);
            if (i > 0) Box(0, .65f + i * .172f, -.27f - i * .028f, 2.38f, .142f, .079f, Wood);
        }
        foreach (int s in Signs)
        {
            float x = .91f * s;
            foreach (int j in Signs) Box(x, .34f, .235f * j, .105f, .53f, .1f, Iron);
            Box(x, .5f, 0, .15f, .1f, .73f, Iron);
            Rod(V(x, .4f, -.26f), V(x, 1.25f, -.41f), .051f, Iron);
            Rod(V(x, .86f, .28f), V(x, .86f, -.31f), .061f, Iron);
            Rod(V(x, .59f, .24f), V(x, .87f, .24f), .05f, Iron);
        }
    }

    private void Rail(float length)
    {
        Solid(0, 1, 0, length, 2, .15f);
        int posts = CeilToInt(length / 2.3f);
        for (int i = 0; i <= posts; i++)
        {
            float x = length * (i / (float)posts - .5f);
            Post(x, .66f, 0, .074f, 1.31f, Iron, 7);
            Oval(x, 1.34f, 0, .103f, .117f, .103f, Gold, 6, 3);
        }
        Box(0, 1.2f, 0, length, .082f, .101f, Iron);
        Box(0, .49f, 0, length, .044f, .049f, Iron);
        Box(0, .81f, 0, length, .044f, .049f, Iron);
    }

    private void Bollard()
    {
        Post(0, .48f, 0, .125f, .83f, Iron);
        Post(0, .78f, 0, .137f, .08f, Gold);
        Oval(0, .89f, 0, .137f, .12f, .137f, Iron);
        Solid(0, .5f, 0, .27f, 1, .27f);
    }

    private void Bin()
    {
        Solid(0, .57f, 0, .64f, 1.12f, .64f);
        Post(0, .6f, 0, .39f, .95f, Iron, 12);
        for (int i = 0; i < 12; i++)
        {
            var a = Polar(i * Tau / 12, .39f);
            Post(a.X, .56f, a.Z, .056f, .8f, Wood, 6);
        }
        Post(0, 1.06f, 0, .46f, .14f, Jade, 12);
        Post(0, 1.14f, 0, .31f, .05f, Iron, 12);
    }

    private void Directions(int side)
    {
        Post(0, 1.91f, 0, .07f, 3.75f, Iron);
        Solid(0, 1.8f, 0, .18f, 3.55f, .18f);
        for (int i = 0; i < 3; i++)
        {
            float y = 3.52f - .46f * i;
            At(0, y, 0, i * Half + (side > 0 ? Pi : 0), () =>
            {
                Box(.3f, 0, 0, 2.12f, .415f, .14f, Jade);
                string text = i switch { 0 => "PIAZZA", 1 => "PORTO", _ => "GIARDINI" };
                Label(text, .3f, 0, .081f, .19f, Cream, 27);
                At(.3f, 0, -.081f, Pi, () => Label(text, 0, 0, 0, .19f, Cream, 27));
            });
        }
        Oval(0, 3.87f, 0, .13f, .17f, .13f, Gold);
    }

    private void Car()
    {
        if (!Modelling) _cars++;
        Color body = One(C("969899"), C("38404b"), C("657b78"), C("dfdbcf"), C("34516a"), C("883c34"));
        Color chrome = C("c9d3cd"), tire = C("28282d");
        Solid(0, .73f, 0, 1.79f, 1.47f, 3.95f);
        Taper(0, .47f, 0, 1.63f, .39f, 3.91f, 1.84f, 4.09f, body);
        Taper(0, .817f, 0, 1.87f, .37f, 4.14f, 1.74f, 3.86f, body);
        Taper(0, 1.32f, -.28f, 1.69f, .74f, 2.92f, 1.43f, 1.84f, Glass);
        Taper(0, 1.72f, -.28f, 1.52f, .16f, 1.96f, 1.23f, 1.64f, Cream);
        foreach (int s in Signs)
        {
            Box(0, .46f, s * 2.04f, 1.87f, .157f, .205f, chrome);
            Box(0, .645f, s * 2.09f, .52f, .15f, .041f, Cream);
            Box(s * .88f, .88f, 0, .037f, .036f, 3.65f, chrome);
            Box(s * .932f, .746f, .053f, .055f, .049f, .24f, chrome);
            Box(s * .963f, 1.083f, .77f, .22f, .166f, .142f, body);
            Rod(V(s * .848f, .98f, -.36f), V(s * .72f, 1.7f, -.36f), .059f, body);
            foreach (int t in Signs)
            {
                Rod(V(s * .82f, .99f, -.28f + t * 1.44f), V(s * .696f, 1.69f, -.28f + t * .9f), .053f, body);
                Rod(V(s * .69f, .37f, t * 1.3f), V(s * 1.004f, .37f, t * 1.3f), .37f, tire, 16);
                Rod(V(s * 1.004f, .37f, t * 1.3f), V(s * 1.03f, .37f, t * 1.3f), .22f, chrome, 14);
                Rod(V(s * 1.03f, .37f, t * 1.3f), V(s * 1.05f, .37f, t * 1.3f), .131f, Iron, 12);
            }
            Rod(V(s * .64f, .76f, 1.91f), V(s * .64f, .76f, 2.08f), .184f, chrome, 12);
            Rod(V(s * .64f, .76f, 2.08f), V(s * .64f, .76f, 2.11f), .135f, Cream, 12);
            Box(s * .66f, .74f, -2.04f, .34f, .19f, .108f, Red);
        }
        Box(0, .84f, 2.025f, .78f, .177f, .046f, Iron);
        for (int i = -3; i <= 3; i++) Box(i * .11f, .841f, 2.052f, .037f, .177f, .03f, chrome);
    }
}
