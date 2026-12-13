using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private static readonly string[][] Cladding = [
        ["d69871", "e0b06e", "d58f7c", "e4ccac", "95b5a8", "c99a73", "d9ae9e"],
        ["a85e46", "ba7960", "ae6950", "c59576", "bb6848"],
        ["bfccbe", "dbbca2", "e4d5bb", "cfb9a1", "d9c299"]
    ];
    private static readonly string[] ShutterTones = ["31695e", "39596a", "697e61", "864b3b"];
    private void Tenement(Plot lot, District zone)
    {
        _houses++;
        float w = lot.Width, d = lot.Depth, h = 4.25f + 3.25f * (lot.Floors - 1);
        Solid(0, h / 2, 0, w, h, d);
        if (zone == District.Business) { HighRise(lot); return; }

        int style = lot.Style;
        var wall = C(One(Cladding[style]), (byte)(11 + style));
        var rim = One(C("e7d4b6"), C("f3e5d0"), C("debf9b"));
        var masonry = C("c8ab8c", 5);
        int wood = Pick(ShutterTones.Length);
        Box(0, 2.08f, 0, w, 4.16f, d, masonry);
        Box(0, 4.13f, 0, w + .1f, .31f, d + .43f, rim);
        Box(0, h - .38f, 0, w + .08f, .15f, d + .31f, rim);
        Box(0, h + .03f, 0, w + .22f, .36f, d + .68f, rim);
        foreach (int s in Signs)
        {
            bool shop = s > 0 ? zone != District.Borgo || Pick(3) != 0 : Pick(5) == 0;
            At(0, 0, s * d / 2, s == 1 ? 0 : Pi, () => Elevation(w, lot, wall, rim, wood, shop, s < 0));
            if (lot.End == s || lot.End == 2)
                At(w * s / 2, 0, 0, s * Half, () => Elevation(d, lot, wall, rim, wood, Pick(4) != 0, false));
            else
                At(w * s / 2, 0, 0, s * Half, () => Panel(d, 4.2f, h - 4.2f, 0, 1, 1, C("ba9f85", 3)));
        }
        At(0, h + .2f, 0, 0, () => Roofscape(lot, zone, rim));
    }

    private void Elevation(float w, Plot lot, Color wall, Color rim, int wood, bool shop, bool court)
    {
        int floors = lot.Floors - 1, style = lot.Style;
        int bays = Max(2, RoundToInt(w / 3.25f));
        float bay = w / bays, h = floors * 3.25f;
        Panel(w, 4.21f, h, 0, bays, floors, wall);
        bool gallery = !court && shop && w >= 10 && Pick(4) == 0;
        bool terrace = !court && (style == 2 || gallery || Pick(3) == 0);
        bool vines = Pick(court ? 2 : 4) == 0;
        GroundFloor(w, wall, shop, gallery, court, false);
        Nearby(() =>
        {
            foreach (int side in Signs)
                Box(side * (w / 2 - .115f), 4.21f + h / 2, .073f, .22f, h, .18f, rim);
            Post(-w / 2 + .17f, (4 + h) / 2, .22f, .066f, 3.92f + h, C("68584b"), 6);
            for (int k = 0; k < floors; k++)
            {
                float y = 4.21f + 3.25f * k;
                if (style != 1 || k == 0 || k == floors - 1) Box(0, y, .09f, w, .14f, .28f, rim);
                bool full = terrace && (k == 0 || k == floors - 1 && style == 2);
                if (full) At(0, y + .09f, 0, 0, () => Balcony(w - .58f));
                for (int i = 0; i < bays; i++)
                {
                    float x = (i + .5f) * bay - w / 2;
                    bool balcony = !full && (court ? Pick(6) == 0 : (k % 2 == 0 && i % 2 == 0 || style == 1 && i == bays / 2));
                    At(x, y + 1.625f, 0, 0, () =>
                    {
                        int frame = style == 0 ? wood : 3 + style;
                        Repeat("Reveal" + frame, 133, () => Reveal(frame), V(bay / 3.2f, 1, 1));
                        if (balcony) At(0, -1.5f, 0, 0, () => Balcony(Min(2.35f, bay - .2f)));
                        else if (!full && Pick(6) == 0) Blooms(0, -1.01f, .37f, .84f);
                    });
                }
            }
            if (vines) At(w / 2 - .36f, 0, .49f, 0, () => Repeat("Climber", 126, Climber, Rand(.91f, 1.16f)));
        });
    }

    private void Reveal(int frame)
    {
        bool shutters = frame < ShutterTones.Length;
        float edge = frame == 5 ? 1.067f : .7f;
        Box(0, -1.136f, .16f, edge * 2 + .42f, .144f, .42f, Cream);
        Box(0, 1.16f, .1f, edge * 2 + .46f, .17f, .33f, Stone);
        foreach (int s in Signs)
        {
            Box((edge + .061f) * s, 0, .046f, .119f, 2.21f, .12f, Cream);
            if (!shutters) continue;
            var wood = C(ShutterTones[frame]);
            At(s * .88f, 0, .153f, -.18f * s, () =>
            {
                Box(s * .25f, 0, 0, .51f, 2.09f, .093f, wood);
                for (int i = -1; i <= 1; i++) Box(s * .25f, .93f * i, .06f, .51f, .092f, .042f, Tone(wood, .73f));
            });
        }
        if (frame == 4)
        {
            Taper(0, 1.395f, .127f, 1.97f, .32f, .36f, .06f, .36f, Cream);
            Taper(0, 1.33f, .32f, 1.38f, .19f, .041f, .04f, .04f, Stone);
        }
    }

    private void Balcony(float width)
    {
        int sections = Max(1, RoundToInt(width / 2.3f));
        float bay = width / sections;
        Box(0, 0, .6f, width, .21f, 1.26f, Cream);
        for (int i = 0; i < sections; i++)
        {
            float x = (i - (sections - 1) / 2f) * bay;
            At(x, 0, 1.15f, 0, () => Repeat("Balustrade", 148, Balustrade, V(bay / 2.3f, 1, 1)));
            if (Pick(3) != 0) Blooms(x, .89f, 1.22f, Min(bay / 1.7f, 1.17f));
        }
        foreach (int s in Signs)
        {
            float x = (width / 2 - .03f) * s;
            Box(x, 1.11f, .62f, .068f, .072f, 1.12f, Iron);
            Box(x, .6f, .58f, .042f, 1, .042f, Iron);
        }
    }

    private void Balustrade()
    {
        Box(0, 1.11f, 0, 2.3f, .079f, .089f, Iron);
        Box(0, .26f, 0, 2.3f, .04f, .06f, Iron);
        for (int i = -5; i <= 5; i++) Box(i * .218f, .57f, 0, .038f, 1.06f, .04f, Iron);
        foreach (int s in Signs) Rod(V(s * .82f, -.59f, -1.1f), V(s * .82f, -.085f, -.22f), .102f, Stone, 4);
    }

    private void Roofscape(Plot lot, District zone, Color rim)
    {
        float w = lot.Width, d = lot.Depth;
        bool mansard = lot.Style == 2 || zone != District.Marina && Pick(5) == 0;
        var tile = mansard ? C("475b61", 4) : C(One("ac5033", "c2623d", "99472f", "b45639"), 4);
        float lift = mansard ? 3.14f : Rand(1.85f, 3.15f);
        float ridge = mansard ? w - 2.4f : w * Rand(.42f, .87f);
        Taper(0, lift / 2, 0, w + .18f, lift, d + .56f, ridge, mansard ? d - 2.5f : .16f, tile);
        if (mansard)
        {
            Taper(0, lift + .46f, 0, ridge, .96f, d - 2.5f, ridge * .8f, .2f, tile);
            int count = Max(2, RoundToInt(w / 3.8f));
            for (int i = 0; i < count; i++)
                At((i - (count - 1) / 2f) * (w - 1) / count, 0, d / 2, 0, () => Repeat("Dormer", 290, Dormer));
        }
        else Box(0, lift, 0, ridge + .16f, .16f, .29f, tile);
        float x = Rand(-.27f, .27f) * w;
        Box(x, lift, -.4f, .71f, 2.38f, .98f, C("aa7055", 5));
        Box(x, lift + 1.14f, -.4f, .9f, .16f, 1.15f, rim);
        if (lot.End != 0 && (zone == District.Marina ? Pick(4) == 0 : Pick(8) == 0))
            At((w / 2 - 1.65f) * Sign(lot.End), 0, d / 2 - 1.6f, 0, () => Repeat("Belvedere", 620, Belvedere));
    }

    private void Dormer()
    {
        Box(0, 1.05f, -.64f, 1.62f, 2.06f, 1.71f, Stone);
        Box(0, 1.16f, .23f, 1.14f, 1.46f, .1f, Glass);
        Box(0, 1.16f, .29f, .075f, 1.47f, .08f, Cream);
        Box(0, .41f, .21f, 1.82f, .17f, .36f, Cream);
        Taper(0, 2.36f, -.62f, 2, .63f, 2.11f, .09f, 2.11f, C("3b5053"));
    }

    private void Belvedere()
    {
        var copper = C("37746e");
        Post(0, 1.94f, 0, 2.27f, 4.28f, Cream, 12);
        Post(0, 4.32f, 0, 2.58f, .42f, Stone, 12);
        for (int i = 0; i < 12; i++) At(0, 0, 0, Tau * (i + .5f) / 12, () =>
        {
            Box(0, 2.57f, 2.21f, .72f, 2.53f, .12f, Glass);
            Box(0, 2.97f, 2.31f, .77f, .07f, .1f, Stone);
        });
        Oval(0, 4.46f, 0, 2.36f, 2.53f, 2.36f, copper, 18, 12);
        Post(0, 7.55f, 0, .93f, 2.23f, copper, 12, .07f);
        Oval(0, 8.73f, 0, .23f, .31f, .23f, Gold);
    }
}
