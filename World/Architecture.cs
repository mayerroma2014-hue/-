using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private static readonly string[] Shops = ["GELATO", "FIORI", "LIMONE", "CAFFÈ", "LIBRERIA", "MARINA", "PANE", "RISTORANTE", "LA PERLA", "OLIVA", "STUDIO", "VINO", "POSTA", "PIZZA", "AL SOLE"];
    private static readonly string[] Stuccos = ["c7896a", "d8b887", "d3a576", "c08e7c", "e0cdb0", "8baaa3", "d5a066", "c6967c", "c0b39e", "adad92", "d39e8e"];
    private int _shopIndex = 2;

    private void House(float w, float d, int floors, int end, bool shopBack)
    {
        _houses++;
        floors++;
        float h = 1 + floors * 3.2f;
        Color wall = C(One(Stuccos), 3);
        Color shutters = One(Jade, C("31586a"), C("557866"), C("865146"), C("386965"));
        Color tiles = C(One("b84b2e", "c7613f", "a74432", "cd6034"), 4);
        Box(0, h / 2, 0, w, h, d, wall, true);
        Box(0, .37f, 0, w + .19f, .72f, d + .2f, C("b49578", 5));
        Box(0, 4, 0, w + .28f, .25f, d + .28f, Cream);
        Box(0, h - .36f, 0, w + .23f, .18f, d + .23f, Stone);
        Box(0, h - .1f, 0, w + .52f, .26f, d + .52f, Cream);
        float roof = Rand(1.6f, 2.7f);
        bool along = Pick(2) == 0;
        float ridgeW = along ? w * .64f : .14f, ridgeD = along ? .14f : d * .61f;
        Taper(0, h + roof / 2, 0, w + .85f, roof, d + .85f, ridgeW, ridgeD, tiles);
        Box(0, h + roof, 0, ridgeW + .11f, .17f, ridgeD + .11f, Tone(tiles, .91f));
        foreach (int s in Signs)
        {
            float x = w * .31f * s;
            Box(x, h + roof * .57f, -1, .67f, roof + .87f, .74f, Stone);
            Box(x, h + roof * 1.07f + .39f, -1, .84f, .19f, .92f, Walnut);
            Post(x, h + roof * 1.07f + .63f, -1, .24f, .34f, Wood);
        }
        At(0, 0, d / 2, 0, () => Facade(w, floors, shutters, true));
        At(0, 0, -d / 2, Pi, () => Facade(w, floors, shutters, shopBack));
        if (end != 0) At(end * w / 2, 0, 0, end * Half, () => Facade(d, floors, shutters, Pick(2) == 0));
        Flush("Palazzo");
    }

    private void Facade(float w, int floors, Color shutters, bool shop)
    {
        int bays = w > 10.9f ? 4 : 3;
        int style = Pick(3);
        foreach (int s in Signs)
        {
            for (int i = 0; i < 7; i++) Box((w / 2 - .32f) * s, .4f + i * .53f, .07f, .6f, .5f, .23f, Stone);
            Box((w / 2 - .25f) * s, 2 + 1.6f * floors, .075f, .38f, 3.2f * floors - 4, .18f, Stone);
        }
        Rod(V(-w / 2 + .58f, .63f, .23f), V(-w / 2 + .58f, 3.2f * floors + .9f, .23f), .073f, Walnut);
        for (int floor = 1; floor < floors; floor++)
        {
            float y = 2.5f + 3.2f * floor;
            if (style != 1) Box(0, y - 1.54f, .06f, w, .11f, .16f, Stone);
            for (int i = 0; i < bays; i++)
            {
                float x = (i - (bays - 1) / 2f) * (w - 1.35f) / bays;
                bool balcony = (floor == 1 && (style != 2 || i % 2 == 0)) || (floor > 1 && style == 2 && i == 1);
                At(x, y, 0, 0, () => Window(shutters, balcony, style));
            }
        }
        if (shop) Shopfront(w, shutters);
        else
        {
            for (int i = -1; i <= 1; i++)
            {
                if (i == 0) At(0, 0, 0, 0, () => Door(shutters));
                else At(i * w * .3f, 2.09f, 0, 0, () => Window(shutters, false, 1));
            }
        }
    }

    private void Window(Color shutters, bool balcony, int style)
    {
        float h = balcony ? 2.35f : 1.82f;
        float y = balcony ? -.19f : 0;
        Box(0, y, .068f, 1.48f, h + .27f, .17f, Cream);
        Box(0, y, .161f, 1.23f, h, .07f, Walnut);
        Box(0, y, .203f, 1.09f, h - .14f, .045f, Pick(4) == 0 ? Glass : C("527080", 8));
        Box(0, y, .24f, .065f, h, .045f, Cream);
        Box(0, y + .32f, .24f, 1.14f, .06f, .045f, Cream);
        Box(0, y + h / 2 + .15f, .13f, 1.68f, .16f, .3f, Cream);
        Box(0, y - h / 2 - .1f, .19f, 1.63f, .15f, .43f, Cream);
        if (style != 0) foreach (int s in Signs)
            {
                Box(.98f * s, y, .14f, .46f, h, .14f, shutters);
                for (int k = -2; k <= 2; k++) Box(.98f * s, y + k * h * .18f, .22f, .36f, .07f, .055f, Tone(shutters, .75f));
            }
        if (balcony)
        {
            Box(0, -1.41f, .49f, 2.33f, .22f, 1.11f, Stone);
            Box(0, -.46f, 1, 2.28f, .073f, .082f, Iron);
            Box(0, -1.15f, 1, 2.28f, .052f, .055f, Iron);
            for (int k = -5; k <= 5; k++) Box(k * .218f, -.91f, 1, .04f, .88f, .04f, Iron);
            foreach (int s in Signs)
            {
                Box(1.09f * s, -.46f, .53f, .068f, .075f, 1, Iron);
                Box(1.09f * s, -.91f, .58f, .047f, .88f, .047f, Iron);
                Rod(V(.86f * s, -2, 0), V(.86f * s, -1.48f, .86f), .1f, Stone, 4);
            }
        }
        if (Pick(4) == 0 || (balcony && Pick(2) == 0))
        {
            float a = balcony ? -.68f : -.94f, b = balcony ? 1.08f : .41f;
            Taper(0, a, b, 1.16f, .28f, .28f, 1.28f, .36f, Wood);
            var flowers = Flower;
            for (int j = -2; j <= 2; j++)
            {
                Oval(j * .24f, a + .18f, b, .23f, .14f, .19f, C("477239"), 5, 3);
                Oval(j * .24f, a + .25f, b + .13f, .114f, .102f, .11f, flowers, 5, 3);
            }
        }
    }

    private void Door(Color paint)
    {
        Box(0, 1.51f, .135f, 1.88f, 2.95f, .32f, Stone, true);
        Box(0, 1.48f, .32f, 1.55f, 2.86f, .1f, paint);
        foreach (int s in Signs)
        {
            Box(s * .36f, 1.92f, .385f, .58f, 1.56f, .038f, Glass);
            Box(s * .36f, .65f, .385f, .58f, .66f, .038f, Tone(paint, .82f));
            Box(s * .1f, 1.24f, .426f, .045f, .36f, .09f, Gold);
        }
        Box(0, .14f, .38f, 2, .19f, .9f, Stone);
    }

    private void Shopfront(float w, Color paint)
    {
        var motif = One(Red, Jade, C("357796"), C("d8912c"), C("ac4051"));
        string sign = Shops[_shopIndex++ % Shops.Length];
        float width = w - 1.38f;
        Solid(0, 1.48f, .24f, width, 2.96f, .47f);
        Box(0, 1.97f, .126f, width, 3.76f, .31f, paint);
        Door(paint);
        foreach (int s in Signs)
        {
            float pane = (width - 2.8f) / 2;
            float x = s * (1.14f + pane / 2);
            Box(x, 1.64f, .30f, pane, 2.17f, .11f, C("375263", 8));
            for (int i = -1; i <= 1; i++)
            {
                Box(x + i * pane / 3, 1.65f, .38f, .049f, 2.24f, .06f, paint);
                float center = x + i * pane / 3;
                Box(center, .74f, .398f, pane * .22f, .27f, .12f, One(Wood, Stone, Walnut));
                At(center, .88f, .43f, 0, () => Display(sign, i));
            }
            Box(x, .5f, .39f, pane + .22f, .12f, .32f, Cream);
            Box(x, 2.26f, .366f, pane, .063f, .064f, paint);
            At(x, 0, .37f, 0, () => Awning(pane + .51f, 2.91f, 1.26f, motif));
        }
        Box(0, 3.4f, .34f, width, .84f, .15f, Tone(paint, .65f));
        Box(0, 3.82f, .44f, width, .052f, .11f, Gold);
        Box(0, 2.98f, .44f, width, .052f, .11f, Gold);
        Label(string.Join(" ", sign.ToCharArray()), 0, 3.39f, .43f, .37f, Cream);
        if (Pick(2) == 0) Pot(w / 2 - .81f, .89f, .89f);
        else At(w / 2 - 1, 0, .96f, -.32f, () => MenuBoard());
    }

    private void Awning(float w, float y, float d, Color color)
    {
        const int stripes = 9;
        float size = w / stripes;
        for (int i = 0; i < stripes; i++)
        {
            float x = i * size - w / 2;
            var c = i % 2 == 0 ? color : Cream;
            Face(V(x, y, 0), V(x, y - .48f, d), V(x + size, y - .48f, d), c, V(x + size, y, 0));
            Face(V(x + size, y, 0), V(x + size, y - .48f, d), V(x, y - .48f, d), c, V(x, y, 0));
            Box(x + size / 2, y - .59f, d, size, .22f, .055f, c);
            Oval(x + size / 2, y - .69f, d, size / 2, .083f, .03f, c, 8, 3);
        }
        foreach (int s in Signs) Rod(V(w * s * .46f, y - 1.1f, 0), V(w * s * .46f, y - .5f, d), .031f, Iron);
    }
}
