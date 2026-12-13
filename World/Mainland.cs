using Godot;
using static Godot.Mathf;
using static CityPlan;

internal sealed partial class Town
{
    private void Mainland(CityPlan plan)
    {
        foreach (var land in Land)
        {
            var center = land.GetCenter();
            Box(center.X, -1, center.Y, land.Size.X, 2, land.Size.Y, C("908175", 18), true);
        }
        Flush("Mainland");
        Seed(163);
        At(0, 0, -74.75f, Pi, () => Bridge(20.5f));
        foreach (int s in Signs)
            At(s * 82.75f, 0, 0, s * Half, () => Bridge(24.5f));

        // The local positive Z axis points out to sea. Split the canal walls at bridge abutments.
        void Bank(float x, float z, float angle, float length) => At(x, 0, z, angle, () => Embankment(length));
        Bank(0, North, Pi, 2 * Edge);
        foreach (int s in Signs)
        {
            int point = s < 0 ? WestPoint : EastPoint;
            Bank(s * Edge, (point + North) / 2f, s * Half, point - North);
            Bank(s * (Edge + Cape) / 2, point, 0, Edge - Cape);
            Bank(s * Cape, (Front + point) / 2f, -s * Half, point - Front);
            if (s == 1)
            {
                Bank(129, Front, 0, 68);
                Bank(216, Front, 0, 68);
                At(172.5f, 0, Front, 0, PleasurePier);
            }
            else Bank(-(Cape + Canal) / 2f, Front, 0, Cape - Canal);
            Bank(s * (Canal + 6) / 2f, -Front, 0, Canal - 6);
            foreach (int t in Signs) Bank(s * Canal, t * (Front + 6) / 2f, -s * Half, Front - 6);
        }
        SmallCraft();
        Flush("Moorings");
        At(0, 0, -148.5f, 0, () => Esplanade(127, true));
        foreach (int s in Signs) At(s * 253, 0, 0, Half, () => Esplanade(316, false));
        At(0, 0, Cross, Half, () => Boulevard(821));
        Flush("Avenues");
        foreach (var block in plan.Blocks)
        {
            Seed(block.Seed);
            var p = block.Bounds.GetCenter();
            At(p.X, 0, p.Y, block.Rotated ? Half : 0, () => BuildBlock(block));
            Flush(block.Zone.ToString());
        }
    }

    private void Bridge(float span)
    {
        Box(0, -.42f, 0, 12.4f, .84f, span, C("887b6d", 5), true);
        Box(0, .014f, 0, 12.4f, .06f, span, C("817971", 2));
        foreach (int s in Signs)
        {
            Box(s * 4.92f, .069f, 0, 2.52f, .13f, span, C("b7b2a4", 1));
            Box(s * 6, .28f, 0, .46f, .49f, span, Stone);
            At(s * 6, 0, 0, Half, () => Rail(span));
            for (int i = -2; i <= 2; i++)
            {
                float z = i * (span - 1) / 4;
                Box(s * 6, .16f, z, .84f, 2.54f, .9f, C("b6a68b", 5));
                Box(s * 6, 1.47f, z, 1, .15f, 1, Stone);
                if (i % 2 == 0) Lamp(s * 5.46f, z);
            }
        }
        Flush("Ponte");
    }

    private void Embankment(float length)
    {
        Box(0, -.57f, -2.56f, length, 1.32f, 5.12f, C("b6afa3", 1));
        Box(0, -.83f, -.34f, length, 1.8f, .8f, C("928475", 5));
        At(0, 0, -.28f, 0, () => Rail(length));
        int slots = FloorToInt(length / 14);
        for (int i = 0; i < slots; i++)
        {
            float x = length * ((i + .5f) / slots - .5f);
            if (i % 3 == 0) StreetLamp(x, -1.2f);
            else if (i % 3 == 1) Seat(x, -1.24f, 0);
            else At(x, 0, -1.3f, 0, () => Planter());
            Tree(x + 2.7f, -4.05f, Rand(6.7f, 9.2f));
        }
        Flush("Quay");
    }

    private void BuildBlock(Block b)
    {
        float w = b.Width, d = b.Depth;
        Box(0, .053f, 0, w, .106f, d, C(b.Zone == District.Borgo ? "aa9f90" : "b4aea0", 1));
        foreach (int s in Signs)
        {
            At(0, 0, s * d / 2, s < 0 ? Pi : 0, () => Sidewalk(w, b.Zone == District.Market, b.Zone));
            At(s * w / 2, 0, 0, s * Half, () => Sidewalk(d, true, b.Zone));
        }
        if (b.Zone == District.Market) { MarketHall(w, d); return; }
        if (b.Zone == District.Park) { PublicGarden(w, d); return; }
        if (b.Zone == District.Cathedral) { Cathedral(); return; }
        foreach (var plot in b.Plots)
            At(plot.X, 0, plot.Z, plot.Row > 0 ? 0 : Pi, () => Tenement(plot, b.Zone));

        var lot = b.Plots[0];
        float court = Abs(lot.Z) - lot.Depth / 2;
        Box(0, .101f, 0, w - 7, .032f, 2 * court, C("b3967d", 2));
        if (b.Zone != District.Business) Alley(w, court, b.Zone);
        foreach (int s in Signs)
        {
            float z = court - 1.42f;
            if (court > 4.8f)
            {
                Box(0, .145f, s * (court / 2 + .7f), w - 17, .07f, court - 2.3f, C("6d794e", 6));
                for (float x = -w / 2 + 11; x < w / 2 - 9; x += 8)
                    Tree(x, s * (z - .55f), Rand(6, 9));
                Seat(3 * s, s * 2.35f, s < 0 ? 0 : Pi);
            }
            else At(s * (w / 2 - 9), 0, s * z, 0, Planter);
        }
    }

    private void Sidewalk(float length, bool passage, District zone)
    {
        Box(0, .069f, 0, length, .138f, .25f, C("d6c4aa", 5));
        Box(0, .024f, .34f, length, .047f, .39f, C("6b6158", 2));
        Box(0, .109f, -1.96f, length - 3.8f, .013f, .15f, C("7a6453", 2));
        int slots = Max(2, FloorToInt((length - 6) / 8));
        int lamp = Pick(slots);
        for (int i = 0; i < slots; i++)
        {
            float x = (length - 6) * ((i + .5f) / slots - .5f);
            if (passage && Abs(x) < 4.4f) continue;
            int prop = Pick(10);
            if (lamp == i) StreetLamp(x, -1);
            else if (zone == District.Marina && prop < 5) Palm(x, -1.19f, Rand(6.3f, 9.7f));
            else if (prop < 6) Tree(x, -1.15f, Rand(6.3f, 10.5f), Pick(10) == 0);
            else if (prop == 6) Seat(x, -1.05f, Pi);
            else if (prop == 7) At(x, 0, -1.13f, 0, Planter);
            else if (prop == 8) At(x, 0, -1.17f, 0, () =>
            {
                Repeat("Bike", 105, () => Bicycle(Jade));
                Solid(0, .62f, 0, 1.7f, 1.17f, .32f);
            });
            var p = World(V(x, 0, 1.42f));
            bool walk = Abs(p.Z - Cross) < 8 || Abs(p.Z) < 8 || (Abs(p.X) < 8 && p.Z > Cross);
            if (!walk && Pick(4) == 0)
            {
                _cars++;
                At(x, 0, 1.42f, Half, () =>
                {
                    Repeat("Auto" + Pick(9), 218, Car, .95f);
                    Solid(0, .76f, 0, 1.89f, 1.52f, 3.94f);
                });
            }
        }
    }

    private void StreetLamp(float x, float z) => At(x, 0, z, 0, () =>
    {
        Repeat("Lamp", 210, () => Lamp(0, 0));
        Solid(0, 2, 0, .36f, 4, .36f);
        Lantern(V(0, 4.18f, 0), 10, "ffd5a1");
    });

    private void Seat(float x, float z, float angle) => At(x, 0, z, angle, () =>
    {
        Repeat("Bench", 125, Bench);
        Solid(0, .57f, 0, 2.31f, .94f, .65f);
    });

    private void Planter()
    {
        Repeat("Planter" + Pick(4), 124, () => FlowerBox(2.25f));
        Solid(0, .47f, 0, 2.25f, .87f, .88f);
    }

    private void PublicGarden(float w, float d)
    {
        if (Pick(2) == 0 && Min(w, d) > 32) Fountain();
        else for (int i = -1; i <= 1; i++) At(i * 5.4f, 0, 0, Half, Pergola);
        foreach (int s in Signs)
            foreach (int t in Signs)
            {
                float width = w / 2 - 6, depth = d / 2 - 6;
                At((width / 2 + 2) * s, 0, (depth / 2 + 2) * t, 0, () =>
                {
                    Box(0, .124f, 0, width, .046f, depth, C("76835a", 6));
                    for (float x = -width / 2 + 3; x < width / 2; x += 7)
                        for (float z = -depth / 2 + 3; z < depth / 2; z += 7)
                            Tree(x + Rand(-1, 1), z + Rand(-1, 1), Rand(7, 12), Pick(8) == 0);
                    Seat(0, -t * (depth / 2 - .5f), t > 0 ? Pi : 0);
                    for (float z = -depth / 2 + 1; z < depth / 2; z += 4)
                        Cypress(s * (width / 2 - .5f), z, Rand(6, 10));
                });
            }
    }
}
