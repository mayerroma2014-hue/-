using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private static readonly string[][] Cladding = [
        ["ccb99d", "cfa97e", "cca08a", "d8c6af", "c7b693", "c4c1b2"],
        ["aa6951", "aa7964", "975f4d", "b68970", "b96b4f"],
        ["b6b9b3", "afaca2", "d8d1be", "b1a79b", "d0b89d"],
        ["365668", "4d6069", "3c555c", "57737c", "485057"]
    ];
    private static readonly string[] SignsOfTrade = ["FARMACIA", "ENOTECA", "PIZZERIA", "PANIFICIO", "MERCATO", "TRATTORIA", "FERRAMENTA", "GALLERIA", "CAFFÈ", "BOTTEGA", "OTTICA", "LIBRERIA", "CINEMA", "SALONE", "PASTICCERIA", "ALBERGO", "FIORISTA", "VINERIA"];
    private void Tenement(Plot lot, District zone)
    {
        _houses++;
        float w = lot.Width, d = lot.Depth, h = 4.25f + 3.25f * (lot.Floors - 1);
        int style = lot.Style;
        var wall = C(One(Cladding[style]), (byte)(11 + style));
        var rim = style == 3 ? C("435358") : One(C("cfbda2"), C("ceccc3"), C("b3a590"));
        bool pitched = style < 2;
        Solid(0, h / 2, 0, w, h, d);
        Box(0, 2.04f, 0, w, 4.08f, d, style == 3 ? Iron : C("998979", 5));
        Box(0, 4.12f, 0, w + .08f, .24f, d + .38f, rim);
        Box(0, h + .045f, 0, w + .16f, .32f, d + .49f, rim);
        foreach (int s in Signs)
        {
            bool shop = s > 0 && (zone != District.Borgo || Pick(3) == 0);
            At(0, 0, s * d / 2, s == 1 ? 0 : Pi, () => Elevation(w, lot, wall, rim, shop, s == 1));
            if (lot.End == s || lot.End == 2)
                At(w * s / 2, 0, 0, s * Half, () => Elevation(d, lot, wall, rim, false, false));
            else
                At(w * s / 2, 0, 0, s * Half, () => Panel(d, 4.23f, h - 4.23f, 0, 1, 1, C("ab9887", 3)));
        }
        if (pitched)
        {
            float lift = Rand(1.6f, 3.6f);
            var tile = C(One("8f4e38", "a25b42", "90513e", "685953", "ab684a"), 4);
            Taper(0, h + .2f + lift / 2, 0, w + .22f, lift, d + .56f, w * Rand(.4f, .89f), .16f, tile);
            float x = Rand(-.27f, .27f) * w;
            Box(x, h + lift * .7f, 0, .72f, lift + .86f, .94f, C("997969", 5));
            Box(x, h + lift * 1.2f + .46f, 0, .97f, .18f, 1.19f, rim);
        }
        else
        {
            float penthouse = style == 3 ? Rand(3.5f, 8) : 2.56f;
            Box(0, h + .28f, 0, w, .2f, d, C("736e67"));
            Box(-w * .1f, h + penthouse / 2, .3f, w * .58f, penthouse, d * .65f, style == 3 ? Glass : C("938b7d", 3));
            Box(-w * .1f, h + penthouse, .3f, w * .6f, .35f, d * .68f, rim);
            for (int i = -1; i <= 1; i++) Box(w * .32f, h + .82f, d * .24f * i, w * .16f, 1.1f, 1.38f, Iron);
            if (style == 3 && Pick(2) == 0)
            {
                Post(0, h + penthouse + 3.4f, 0, .13f, 7, Iron, 5, .056f);
                Post(0, h + penthouse + 7, 0, .12f, .38f, Bulb, 5);
            }
        }
    }

    private void Elevation(float w, Plot lot, Color wall, Color rim, bool shop, bool front)
    {
        int floors = lot.Floors - 1, style = lot.Style;
        int bays = Max(2, RoundToInt(w / (style == 3 ? 2.24f : 3.14f)));
        float bay = w / bays;
        Panel(w, 4.21f, floors * 3.25f, 0, bays, floors, wall);
        Panel(w - .42f, .42f, 3.48f, .03f, bays, 1, shop ? C("3e4c4e", 15) : wall);
        var trim = style == 3 ? Iron : rim;
        bool balconies = front && style != 3 && Pick(5) != 0;
        Nearby(() =>
        {
            if (style == 3)
            {
                for (int i = 0; i < bays; i += 3)
                    Box((i + .06f) * bay - w / 2, 4.25f + floors * 1.625f, .1f, .19f, floors * 3.25f, .39f, trim);
            }
            else
            {
                float drain = -w / 2 + .19f;
                Post(drain, (4 + floors * 3.25f) / 2, .16f, .069f, 3.6f + floors * 3.25f, C("61534a"), 6);
                for (int k = 0; k < floors; k++)
                {
                    float y = 4.38f + 3.25f * k;
                    if (style == 2 || k == 0 || k == floors - 1) Box(0, y, .071f, w, .15f, .24f, trim);
                    if (balconies && (k == 0 || style == 2 || k % 2 == 0))
                    {
                        float size = style == 2 ? w - .86f : 2.19f;
                        int index = style == 2 ? 0 : k % 4 == 0 ? 1 : bays - 2;
                        float x = style == 2 ? 0 : (index + .5f) * bay - w / 2;
                        At(x, y + .24f, 0, 0, () => Loggia(size, trim));
                    }
                }
            }
            if (front)
            {
                var paint = One(C("334643"), C("54392d"), C("373839"), C("384756"));
                float door = shop ? 0 : -.5f * w + bay * .5f;
                At(door, 0, .06f, 0, () => Door(paint));
                if (shop)
                {
                    Box(0, 3.42f, .17f, w - .36f, .89f, .29f, paint);
                    string sign = SignsOfTrade[Pick(SignsOfTrade.Length)];
                    Label(sign, 0, 3.42f, .34f, .39f, Cream, 60);
                    if (w > 9)
                    {
                        At(w / 2 - .94f, 0, 1.27f, Half, () =>
                        {
                            Box(0, 3.83f, 0, 2.55f, .075f, .087f, Iron);
                            Box(0, 3.27f, 0, 2, .85f, .15f, paint);
                            foreach (int side in Signs)
                            {
                                Box(side * .72f, 3.72f, 0, .052f, .21f, .06f, Iron);
                                At(0, 3.27f, .087f * side, side > 0 ? 0 : Pi, () => Label(sign, 0, 0, 0, .177f, Cream, 37));
                            }
                        });
                        if (sign is "TRATTORIA" or "ENOTECA" or "CAFFÈ" or "PIZZERIA")
                            At(-w * .29f, 0, 1.55f, .08f, () => CafeTable(false));
                        else if (Pick(3) == 0) At(-w * .35f, 0, 1.12f, 0, Planter);
                        if (Pick(4) == 0) At(w * .36f, 0, 1.11f, -.48f, MenuBoard);
                    }
                    Color fabric = One(C("6b3932"), C("2c5149"), C("b09b7f"), C("435464"));
                    bool canopy = Pick(3) != 0;
                    foreach (int s in Signs)
                    {
                        float size = w * .5f - 1.51f;
                        float x = s * (1.09f + size / 2);
                        if (canopy)
                        {
                            var a = V(x - size / 2, 3, .18f); var b = V(x - size / 2, 2.47f, 1.75f);
                            var shift = Vector3.Right * size;
                            Face(a, b, b + shift, fabric, a + shift); Face(a + shift, b + shift, b, fabric, a);
                            Box(x, 2.39f, 1.75f, size, .2f, .07f, fabric);
                            foreach (int t in Signs) Rod(V(x + t * size * .46f, 2.15f, .12f), V(x + t * size * .46f, 2.45f, 1.73f), .023f, Iron, 4);
                        }
                        Box(x, .47f, .11f, size, .18f, .41f, rim);
                    }
                }
                else
                {
                    Box(door, 3.18f, .4f, 2.23f, .16f, 1.25f, rim);
                    Box(door + 1.14f, 2, .16f, .32f, .28f, .12f, Iron);
                    Label(Pick(180).ToString(), door + 1.14f, 2, .235f, .117f, Cream, 18);
                }
            }
        });
    }

    private void Loggia(float width, Color rim)
    {
        Box(0, 0, .56f, width, .17f, 1.18f, rim);
        Box(0, 1.02f, 1.07f, width, .068f, .065f, Iron);
        Box(0, .21f, 1.07f, width, .035f, .056f, Iron);
        int rods = CeilToInt(width / .22f);
        for (int i = 0; i <= rods; i++)
        {
            float x = (i / (float)rods - .5f) * (width - .06f);
            Face(V(x-.022f,.08f,1.07f), V(x+.022f,.08f,1.07f), V(x+.022f,1,1.07f), Iron, V(x-.022f,1,1.07f));
        }
        foreach (int s in Signs)
        {
            Box((width / 2 - .03f) * s, 1.02f, .55f, .06f, .06f, 1.07f, Iron);
            Box((width / 2 - .03f) * s, .53f, .55f, .04f, .95f, .04f, Iron);
        }
        if (Pick(3) == 0)
        {
            Box(0, .87f, 1.14f, 1.3f, .23f, .32f, Walnut);
            Box(0, 1.06f, 1.14f, 1.38f, .18f, .38f, C("527340", 16));
        }
    }
}
