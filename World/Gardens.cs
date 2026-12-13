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
        Solid(x, height / 4, z, height * .06f, height / 2, height * .06f);
        At(x, .1f, z, Rand(0, Tau), () =>
        {
            int variant = blossom ? 4 : Pick(4);
            Repeat("Canopy" + variant, 147, () => Canopy(variant, false), height / 8);
            Repeat("Grove" + variant, 590, () => Canopy(variant, true), height / 8, 144);
        });
    }

    private void Canopy(int variant, bool distant)
    {
        var leaf = C(variant switch { 0 => "7d9548", 1 => "718846", 2 => "597b43", 3 => "829353", _ => "d88c97" }, 16);
        var bark = C("605043", 6);
        if (distant)
        {
            Post(0, 2.5f, 0, .23f, 5, bark, 5, .1f);
            Oval(0, 5.86f, 0, 3.27f, 2.43f, 3.27f, Tone(leaf, .88f), 9, 6, .23f);
            return;
        }
        Post(0, .016f, 0, .63f, .075f, C("4b4136"), 12);
        var fork = V(.09f, 2.95f, -.12f);
        Rod(Vector3.Zero, fork, .236f, bark, 9, .147f);
        for (int i = 0; i < 10; i++)
        {
            float a = i * 2.4f;
            var joint = fork + Polar(a, Rand(.42f, 1.08f), Rand(.66f, 1.28f));
            var tip = Polar(a, i < 7 ? Rand(1.35f, 1.91f) : .64f, i < 7 ? Rand(4.6f, 6.1f) : Rand(6.1f, 7.2f));
            Rod(fork, joint, .113f, bark, 5, .072f);
            Rod(joint, tip, .079f, bark, 5, .025f);
            for (int j = 0; j < 6; j++)
            {
                var p = tip + Polar(j * 2.4f, Rand(.24f, .97f), Rand(-.58f, .65f));
                Rod(tip, p, .032f, bark, 3, .008f);
                var color = Tone(leaf, Rand(.72f, 1.13f) * (.48f + p.Y * .087f));
                float r = Rand(.57f, .95f);
                Oval(p.X, p.Y, p.Z, r, r * .78f, r, color, 6, 4, .39f);
                for (int k = 0; k < 13; k++)
                {
                    var q = p + Polar(k * 2.4f, r * .89f, Rand(-.48f, .5f));
                    var axis = Polar(k, .27f, Rand(-.27f, .23f));
                    var across = Polar(k + Half, .25f, .17f);
                    var tint = Tone(color, Rand(.87f, 1.21f));
                    Face(q - axis, q + across, q + axis, tint);
                    Face(q - axis, q - across, q + axis, tint);
                }
            }
        }
    }

    private void Cypress(float x, float z, float h)
    {
        _trees++;
        Post(x, h * .24f, z, .16f, h * .48f, Wood);
        Solid(x, h / 2, z, .63f, h, .63f);
        At(x, 0, z, 0, () => Repeat("Cypress", 330, () =>
        {
            Oval(0, 4.65f, 0, .68f, 3.69f, .68f, C("34553b", 16), 9, 8, .16f);
            for (int i = 0; i < 38; i++)
            {
                var p = Polar(i * 2.39f, .55f - i * .011f, 1.91f + i * .17f);
                float r = .38f - .005f * i;
                Oval(p.X, p.Y, p.Z, r, .86f, r, Tone(C("466138", 16), Rand(.74f, 1.22f)), 5, 4, .35f);
            }
        }, h / 8.6f));
    }

    private void Palm(float x, float z, float h)
    {
        _trees++;
        Solid(x, h / 2, z, .51f, h, .51f);
        At(x, 0, z, 0, () => Repeat("PalmTrunk", 482, () =>
        {
            for (int i = 0; i < 33; i++)
            {
                float r = .222f + .113f * Pow(Abs(i - 15) / 17f, 4);
                Post(0, 8 * (i + .5f) / 33, 0, r, .251f, Tone(C("90745b", 6), Rand(.84f, 1.09f)), 8, r - .028f);
            }
        }, V(1, h / 8, 1)));
        for (int i = 0; i < 15; i++)
        {
            float length = Rand(.87f, 1.15f);
            int tier = (i % 3 + Pick(2)) % 3;
            At(x, h, z, i * 2.4f, () => Repeat("Frond" + tier, 362, () => Frond(tier), length));
        }
    }

    private void Frond(int tier)
    {
        var leaf = C(tier switch { 0 => "517337", 1 => "679849", _ => "779e49" }, 16);
        Vector3 Spine(float t) => V(.21f * t * t, (3.8f + tier) * t - (5.23f - tier * .58f) * t * t, (3.68f - tier * .29f) * t);
        for (int i = 0; i < 7; i++) Rod(Spine(i / 7f), Spine((i + 1) / 7f), .061f - .007f * i, leaf, 4);
        for (int i = 1; i < 23; i++)
        {
            float t = i / 24f;
            float r = (.09f + .54f * Sin(Pi * t)) * Rand(.79f, 1.1f);
            var a = Spine(t);
            var b = Spine(t + .055f);
            foreach (int s in Signs)
            {
                var tip = a + V(s * r, -.47f * r - .19f * t, .69f * r);
                var c = Tone(leaf, Rand(.83f, 1.16f));
                Face(a, tip, b, c);
                Face(a, b, tip, c);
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
            Oval(x, .91f, 0, .42f, .32f, .45f, C("537b42", 16), 6, 4, .25f);
            var bloom = Flower;
            for (int i = 0; i < 5; i++)
            {
                float a = x + Rand(-.16f, .16f), b = Rand(-.31f, .31f);
                float y = 1.16f + .074f * Cos(i * 2.4f);
                for (int j = 0; j < 4; j++)
                    Oval(a + .061f * Cos(j * Half), y, b + .061f * Sin(j * Half), .074f, .082f, .074f, bloom, 4, 3);
            }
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
