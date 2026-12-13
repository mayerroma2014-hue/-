using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void MarketHall(float width, float depth)
    {
        _houses++;
        float halfLength = (width - 16) / 2;
        int bays = Max(3, FloorToInt(halfLength / 3.32f));
        float spacing = 2 * halfLength / bays;
        var enamel = C("21544f");
        Box(0, .106f, 0, width - 4, .046f, 19, C("d7bca2", 19));
        Box(0, .13f, 0, width - 4, .024f, 4.3f, C("c4a183", 18));
        Vector3 Vault(float x, int i) => V(x, 6.57f + 5.73f * Sin(i * Pi / 20), 8.6f * Cos(i * Pi / 20));
        for (int i = 0; i <= 20; i++)
        {
            var a = Vault(-halfLength, i); var b = Vault(halfLength, i);
            Rod(a, b, .102f, enamel);
            if (i == 20) continue;
            var c = Vault(halfLength, i + 1); var d = Vault(-halfLength, i + 1);
            Face(a, d, c, i < 4 || i > 15 ? C("41716b") : Glass, b);
            Face(a, b, c, i < 4 || i > 15 ? enamel : C("a3bfbe", 7), d);
        }
        foreach (int s in Signs)
        {
            Box(0, 6.5f, s * 8.6f, 2 * halfLength + .8f, .46f, .58f, enamel);
            Box(0, 6.32f, s * 8.6f, 2 * halfLength + .81f, .09f, .62f, Gold);
            for (float x = -halfLength; x < halfLength; x += 7.2f)
            {
                Tree(x, s * 12, Rand(8, 11), Pick(4) == 0);
                Seat(x + 2.56f, s * 11.85f, s < 0 ? 0 : Pi);
            }
            At(s * halfLength, 0, 0, s * Half, () => MarketClock(enamel));
        }
        for (int i = 0; i <= bays; i++)
        {
            float x = -halfLength + i * spacing;
            for (int j = 0; j < 20; j++) Rod(Vault(x, j), Vault(x, j + 1), .19f, enamel);
            foreach (int side in Signs)
            {
                float z = 8.6f * side;
                Post(x, 3.42f, z, .2f, 6.61f, enamel, 10);
                Box(x, .7f, z, .84f, 1.29f, .84f, C("c69268", 5));
                Box(x, 1.39f, z, .95f, .17f, .95f, Stone);
                Solid(x, 3.3f, z, .84f, 6.6f, .84f);
                Rod(V(x, 4.63f, z), V(x, 6.6f, z * .71f), .1f, enamel);
                if (i == bays) continue;
                float pitch = x + spacing / 2;
                At(pitch, 0, side * 4.82f, side > 0 ? Pi : 0, () => Stall(Pick(3)));
                At(pitch, 0, side * 7.45f, 0, Planter);
            }
            if (i == 0 || i == bays) continue;
            Rod(V(x, 12, 0), V(x, 5.24f, 0), .05f, Iron);
            Post(x, 5.21f, 0, .83f, .37f, enamel, 12, .21f);
            Oval(x, 4.96f, 0, .37f, .29f, .37f, Bulb);
            Lantern(V(x, 4.67f, 0), 10, "ffab63");
            At(x, 0, 0, Half, () => Garland(17.21f, 6.17f));
        }
        if (depth < 45) return;
        foreach (int s in Signs) for (int i = -2; i <= 2; i++)
            At(i * 4.97f, 0, s * 16.71f, 0, () => Bistro(true));
    }

    private void MarketClock(Color enamel)
    {
        Box(0, 6.44f, 0, 17.64f, .61f, .69f, enamel);
        Box(0, 5.28f, .05f, 11.55f, 1.79f, .51f, enamel);
        foreach (int s in Signs)
        {
            Box(0, 5.28f + .78f * s, .32f, 11.5f, .066f, .072f, Gold);
            At(6.07f * s, 0, 1.4f, 0, Planter);
            StreetLamp(s * 7.75f, 2.37f);
        }
        Label("M E R C A T O   •   A Z U R", 0, 5.2f, .34f, .57f, Cream, 103);
        var hub = V(0, 7.94f, .06f);
        for (int i = 0; i <= 20; i++)
            Rod(hub, V(8.6f * Cos(i * Pi / 20), 6.57f + 5.73f * Sin(i * Pi / 20), 0), .076f, enamel);
        Rod(hub, hub + V(0, 0, .44f), 1.89f, Gold, 36);
        Rod(hub, hub + V(0, 0, .51f), 1.74f, enamel, 36);
        Rod(hub, hub + V(0, 0, .56f), 1.52f, Cream, 36);
        for (int i = 0; i < 12; i++)
        {
            var v = V(Sin(i * Pi / 6), Cos(i * Pi / 6), 0);
            Rod(hub + v * 1.16f + V(0, 0, .58f), hub + v * 1.43f + V(0, 0, .58f), .057f, Iron, 4);
        }
        Rod(hub + V(0, 0, .61f), hub + V(-.72f, .51f, .61f), .082f, Iron);
        Rod(hub + V(0, 0, .61f), hub + V(1, .65f, .61f), .062f, Iron);
        Oval(0, hub.Y, .74f, .137f, .137f, .137f, Gold);
    }
}
