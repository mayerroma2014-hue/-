using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void Gardens()
    {
        foreach (int x in Signs)
            foreach (int z in Signs)
            {
                At(9.7f * x, 0, 8.9f * z, 0, () =>
                {
                    Box(0, .16f, 0, 12.5f, .17f, 11, C("8daa56", 6));
                    Box(0, .31f, 5.34f * z, 12.56f, .33f, .42f, Stone, true);
                    Box(6.12f * x, .31f, 0, .42f, .33f, 10.64f, Stone, true);
                    At(0, 0, 5.35f * z, 0, () => Rail(12.2f));
                    At(6.08f * x, 0, 0, Half, () => Rail(10.66f));
                    for (int i = -2; i <= 2; i++)
                    {
                        Cypress(i * 2.41f, 4.49f * z, Rand(5.4f, 9.7f));
                        Pot(4.94f * x, i * 1.73f, .65f);
                    }
                    Tree(-1.9f * x, .21f, 7.88f, true);
                    Tree(2.61f * x, 1.36f * z, 6.92f);
                    var petals = One(Red, C("ee75a6"), Cream, C("ffbc37"));
                    for (int i = 0; i < 86; i++)
                    {
                        float a = Rand(-5.84f, 5.84f), b = Rand(-4.96f, 4.96f);
                        Oval(a, .29f, b, .21f, .19f, .21f, C("578939"), 5, 3);
                        Oval(a, .46f, b, .126f, .13f, .126f, petals, 5, 3);
                    }
                    At(0, 0, -4.8f * z, z > 0 ? Pi : 0, Bench);
                    At(-5.5f * x, 0, 0, -Half * x, Bench);
                    Lamp(-4.74f * x, -3.96f * z);
                });
            }
        Flush("Giardini");
        Post(0, .13f, 0, 4.66f, .06f, Stone, 24);
        Post(0, .18f, 0, 4.15f, .08f, Cream, 24);
        for (int i = 0; i < 8; i++)
        {
            float a = Tau * (i + .5f) / 8;
            var p = Polar(a, 3.69f);
            At(p.X, 0, p.Z, a, () =>
            {
                Post(0, .61f, 0, .31f, 1.1f, Stone);
                Post(0, 2.53f, 0, .18f, 3.36f, Cream, 10, .13f);
                Post(0, 4, 0, .19f, .4f, Stone, 10, .37f);
                Solid(0, 2, 0, .43f, 4, .43f);
            });
        }
        Post(0, 4.28f, 0, 4.25f, .27f, Wood, 16);
        Post(0, 4.53f, 0, 4.57f, .31f, Iron, 16);
        Post(0, 5.9f, 0, 4.68f, 2.62f, Jade, 16, .96f);
        Post(0, 7.55f, 0, 1, .74f, Cream, 12);
        Post(0, 8.4f, 0, 1.3f, 1.08f, Jade, 12, .06f);
        Oval(0, 9, 0, .21f, .21f, .21f, Gold);
        At(0, 0, 0, 0, () => CafeTable(false));
    }

    private void Tree(float x, float z, float height, bool blossom = false)
    {
        _trees++;
        var bark = C("78533b");
        float h = height * .53f;
        Post(x, .14f, z, .73f, .16f, Stone, 12);
        Post(x, .25f, z, .62f, .11f, Walnut, 12);
        Post(x, h / 2, z, .215f, h, bark, 8, .14f);
        Solid(x, h / 2, z, .44f, h, .44f);
        Color leaf = blossom ? C("ed86a3") : One(C("75a039"), C("85a647"), C("579451"), C("649241"));
        for (int i = 0; i < 8; i++)
        {
            var p = V(x, h, z) + Polar(i * 2.4f, Rand(.128f, .23f) * height, Rand(.03f, .19f) * height);
            Rod(V(x, h * .53f, z), p, .097f, bark, 6, .045f);
            float r = height * Rand(.148f, .22f);
            Oval(p.X, p.Y, p.Z, r * 1.2f, r, r, Tone(leaf, Rand(.81f, 1.11f)), 8, 5, .24f);
            var q = p + Polar(i * 2.4f, r * .85f, .21f);
            Oval(q.X, q.Y, q.Z, r * .56f, r * .56f, r * .56f, Tone(leaf, 1.1f), 6, 4, .22f);
        }
        Oval(x, height * .79f, z, .26f * height, .22f * height, .26f * height, Tone(leaf, 1.15f), 9, 6, .18f);
    }

    private void Cypress(float x, float z, float h)
    {
        _trees++;
        Post(x, h * .24f, z, .16f, h * .48f, Wood);
        Solid(x, h / 2, z, .63f, h, .63f);
        Oval(x, h * .52f, z, .76f, h * .36f, .77f, C("346751"), 8, 6, .14f);
        Oval(x, h * .74f, z, .54f, h * .3f, .54f, C("478056"), 8, 6, .17f);
    }

    private void Palm(float x, float z, float h)
    {
        _trees++;
        Solid(x, h / 2, z, .51f, h, .51f);
        for (int i = 0; i < 17; i++) Post(x, h * (i + .5f) / 17, z, .29f, h / 17, Wood, 9, .22f);
        for (int i = 0; i < 15; i++)
        {
            float a = i * 2.4f;
            var center = V(x, h, z);
            var p = center + Polar(a, 1.83f, i % 2 == 0 ? 1 : .37f);
            var tip = center + Polar(a, Rand(2.6f, 3.55f), i % 2 == 0 ? .3f : -1.02f);
            var leaf = One(C("428453"), C("72a747"), C("5a9d49"));
            foreach (int s in Signs)
            {
                var q = p + Polar(a + Half * s, .43f, -.32f);
                Face(center, q, p, leaf); Face(center, p, q, leaf);
                Face(p, q, tip, leaf); Face(p, tip, q, leaf);
            }
        }
    }

    private void FlowerBox(float width)
    {
        Taper(0, .4f, 0, width - .27f, .69f, .65f, width, .92f, Stone);
        Solid(0, .47f, 0, width, .87f, .88f);
        Box(0, .73f, 0, width + .11f, .16f, 1.01f, Cream);
        for (float x = -width / 2 + .19f; x < width / 2; x += .31f)
        {
            Oval(x, .91f, 0, .42f, .32f, .45f, C("578943"), 6, 4, .21f);
            var bloom = Flower;
            for (int i = 0; i < 5; i++) Oval(x + Rand(-.16f, .16f), 1.15f, Rand(-.31f, .31f), .13f, .154f, .13f, bloom, 5, 3);
        }
    }

    private void Pot(float x, float z, float size)
    {
        Post(x, .41f * size, z, .27f * size, .81f * size, C("c56840"), 9, .46f * size);
        Post(x, .78f * size, z, .48f * size, .14f * size, Wood, 9);
        Solid(x, .55f * size, z, .68f * size, 1.1f * size, .68f * size);
        Oval(x, size, z, .51f * size, .44f * size, .5f * size, C("6a9b39"), 8, 5, .21f);
        for (int i = 0; i < 7; i++)
        {
            var p = V(x, size, z) + Polar(i * Tau / 7, size * .39f, size * Rand(-.07f, .33f));
            Oval(p.X, p.Y, p.Z, .14f, .14f, .14f, Flower, 5, 3);
        }
    }
}
