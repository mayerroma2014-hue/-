using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private static readonly string[] Trades = ["FARMACIA", "ENOTECA", "PIZZERIA", "PANIFICIO", "MERCATO", "TRATTORIA", "FIORI", "GALLERIA", "CAFFÈ", "BOTTEGA", "OTTICA", "LIBRERIA", "CINEMA", "SALONE", "PASTICCERIA", "ALBERGO", "GELATO", "VINERIA"];
    private static readonly string[] BusinessNames = ["LIDO", "BANCA AZUR", "STUDIO", "PORTA EST", "MILANO", "GRAND HOTEL", "ORO", "RIVIERA", "CAFFÈ"];
    private static readonly string[] CanvasTones = ["953d35", "346358", "bb772e", "345970", "87364b"];

    private void GroundFloor(float w, Color wall, bool shop, bool gallery, bool court, bool modern)
    {
        int bays = Max(2, RoundToInt(w / 3.16f));
        float size = w / bays;
        int fabric = Pick(CanvasTones.Length);
        var wood = modern ? Iron : Tone(C(CanvasTones[fabric]), .72f);
        Panel(w - .4f, .44f, 3.39f, .035f, bays, 1, shop ? C("344e50", 15) : wall);
        Nearby(() => Fittings(w, size, bays, wood, fabric, shop, gallery, court, modern));
    }

    private void Fittings(float w, float size, int bays, Color wood, int fabric, bool shop, bool gallery, bool court, bool modern)
    {
        float door = shop ? 0 : -.5f * w + size * .5f;
        At(door, 0, .06f, 0, () => Door(wood));
        if (!shop)
        {
            Box(door, 3.21f, .48f, 2.49f, .21f, 1.32f, Stone);
            Box(door + 1.14f, 2, .16f, .32f, .28f, .12f, Iron);
            Label((1 + Pick(179)).ToString(), door + 1.14f, 2, .235f, .117f, Cream, 18);
            for (int i = 1; i < bays; i++)
            {
                float x = door + i * size;
                Box(x, .94f, .18f, size * .71f, .16f, .38f, Cream);
                if (Pick(2) == 0) Blooms(x, 1.09f, .41f, .98f);
            }
            if (!court) At(w / 2 - .71f, 0, .89f, 0, PottedOlive);
            return;
        }

        string name = One(modern ? BusinessNames : Trades);
        Box(0, 3.46f, .19f, w - .21f, .95f, .36f, wood);
        foreach (int s in Signs) Box(0, 3.46f + s * .39f, .389f, w - .33f, .041f, .059f, Gold);
        Label(string.Join(" ", name.ToCharArray()), 0, 3.46f, .399f, .38f, Cream, 63);
        bool cafe = name is "TRATTORIA" or "ENOTECA" or "PIZZERIA" or "CAFFÈ" or "GELATO";
        bool tent = !modern && !court && !gallery && Pick(5) != 0;
        foreach (int s in Signs)
        {
            float pane = w * .5f - 1.52f;
            float x = s * (1.09f + pane / 2);
            Box(x, .52f, .19f, pane, .2f, .41f, Stone);
            Box(x, 2.45f, .12f, pane, .086f, .15f, wood);
            foreach (int t in Signs) Box(x + t * pane / 2, 1.69f, .13f, .18f, 2.7f, .23f, wood);
            if (tent) At(x, 0, .19f, 0, () => Repeat("Shade" + fabric, 130,
                () => Awning(4, 2.99f, 1.53f, C(CanvasTones[fabric])), V(pane / 4, 1, 1)));
            if (!modern && !court)
            {
                string goods = name switch { "LIBRERIA" => "LIBRERIA", "FIORI" => "FIORI", "VINERIA" or "ENOTECA" => "VINO", _ => "PANE" };
                At(x, .65f, .27f, 0, () => Repeat("Goods" + goods, 85, () =>
                {
                    for (int i = -1; i <= 1; i++) At(i * .78f, 0, 0, 0, () => Display(goods, i));
                }));
            }
        }
        if (court || modern) Lantern(V(0, 2.88f, 1.35f), 5.6f, "ffb371");
        if (court) return;
        if (gallery)
        {
            int spans = Max(3, RoundToInt(w / 4.3f) | 1);
            float span = (w - .45f) / spans;
            Box(0, 4.13f, 1.31f, w, .29f, 2.89f, Stone);
            for (int i = 0; i < spans; i++)
            {
                float x = span * (i - spans / 2);
                At(x, 0, 2.4f, 0, () => Repeat("Portico", 163, () => Arch(4, 2.14f, .56f, Stone), V(span / 4, 1, 1)));
                foreach (int s in Signs) Solid(x + s * .408f * span, 1.3f, 2.4f, .2f * span, 2.6f, .67f);
            }
            Lantern(V(0, 3.59f, 1.47f), 6, "ffbe81");
        }
        else if (modern)
        {
            Box(0, 4.01f, 1.27f, w - .3f, .25f, 2.62f, Iron);
            Box(0, 3.9f, 2.55f, w - .42f, .062f, .05f, Bulb);
            foreach (int s in Signs)
            {
                Box(s * (w / 2 - .55f), 2, 2.13f, .38f, 4, .48f, C("ae8153"), true);
                At(s * w * .28f, 0, 1.22f, 0, PottedOlive);
            }
        }
        else
        {
            if (w > 9) At(w / 2 - .92f, 0, 1.16f, Half, () =>
            {
                Box(0, 3.91f, 0, 2.36f, .075f, .087f, Iron);
                Box(0, 3.42f, 0, 2.04f, .77f, .15f, wood);
                foreach (int side in Signs)
                {
                    Box(side * .72f, 3.84f, 0, .052f, .21f, .06f, Iron);
                    At(0, 3.42f, .087f * side, side > 0 ? 0 : Pi, () => Label(name, 0, 0, 0, .177f, Cream, 37));
                }
            });
            if (cafe && w > 9)
            {
                foreach (int s in Signs) At(s * w * .292f, 0, 1.24f, Half, () => Bistro(false));
                At(w * .17f, 0, 2.15f, -.38f, MenuBoard);
            }
            else
            {
                At(-w * .36f, 0, 1.02f, 0, PottedOlive);
                if (Pick(2) == 0) At(w * .28f, 0, 1.13f, 0, Planter);
            }
        }
    }

    private void Bistro(bool shade)
    {
        Repeat((shade ? "Parasol" : "Bistro") + Pick(3), 144, () => CafeTable(shade));
        Solid(0, .56f, 0, 1.14f, 1.05f, 2.57f);
    }

    private void PottedOlive()
    {
        Repeat("Olive", 114, () =>
        {
            Post(0, .51f, 0, .27f, .88f, C("b55e40"), 12, .49f);
            Post(0, .91f, 0, .52f, .14f, Wood, 12);
            Post(0, 1.36f, 0, .062f, 1.12f, Walnut, 7);
            for (int i = 0; i < 13; i++)
            {
                var p = Polar(i * 2.4f, .32f, 1.78f + Rand(-.24f, .43f));
                Oval(p.X, p.Y, p.Z, .36f, .42f, .35f, Tone(C("63814b", 16), Rand(.77f, 1.26f)), 6, 4, .3f);
            }
        });
        Solid(0, .64f, 0, .91f, 1.24f, .91f);
    }

    private void Blooms(float x, float y, float z, float scale) => At(x, y, z, 0, () =>
    {
        int type = Pick(3);
        Repeat("Geranium" + type, 121, () =>
        {
            var flower = type == 0 ? C("df375b") : type == 1 ? C("f76143") : Cream;
            Taper(0, 0, 0, 1.25f, .25f, .27f, 1.36f, .39f, C("aa5031"));
            for (int i = -3; i <= 3; i++)
            {
                float h = Rand(.14f, .32f);
                Oval(i * .198f, h, .08f, .23f, .17f, .22f, C("507936", 16), 5, 3, .23f);
                Oval(i * .198f, h + .09f, .19f, .143f, .131f, .133f, flower, 5, 3, .25f);
            }
        }, scale);
    });

    private void Climber()
    {
        for (int i = 0; i < 8; i++)
        {
            var a = V(-.27f * Sin(i), i * .78f, 0);
            var b = V(-.27f * Sin(i + 1), (i + 1) * .78f, 0);
            Rod(a, b, .068f, Walnut, 5);
            if (i >= 3) Flowers(b, .57f);
        }
        for (int i = 0; i < 12; i++) Flowers(V(-i * .3f, 4.42f + .19f * Sin(i), .27f), .55f - .019f * i);
    }

    private void Flowers(Vector3 p, float r)
    {
        Oval(p.X, p.Y, p.Z, r, .81f * r, .74f * r, C("436233", 16), 6, 4, .36f);
        for (int j = 0; j < 21; j++)
        {
            var q = p + Polar(2.4f * j, r * .77f, r * Rand(-1, .65f));
            var tone = One(C("cf4466", 16), C("f76d8b", 16), C("943355", 16), C("587f35", 16), C("71934f", 16));
            Oval(q.X, q.Y, q.Z, r * .32f, r * .31f, r * .32f, tone, 4, 3, .37f);
            for (int k = 0; k < 8; k++)
            {
                var a = q + Polar(k * 2.4f, .19f * r, Rand(-.25f, .16f) * r);
                var axis = Polar(k * 2.4f, r * .29f, -.22f * r);
                var wing = Polar(k * 2.4f + Half, r * .16f, .16f * r);
                var leaf = Tone(tone, Rand(.74f, 1.24f));
                Face(a - wing, a + wing, a + axis, leaf);
                Face(a + wing, a - wing, a + axis, leaf);
            }
        }
    }
}
