using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void Display(string sign, int slot)
    {
        if (sign is "LIBRERIA" or "POSTA" or "STUDIO")
        {
            for (int i = -3; i <= 3; i++)
            {
                float h = .29f + .036f * ((3 + i + slot + 4) % 5);
                var cover = (i + 3) % 3 == 0 ? Red : (i + 3) % 3 == 1 ? Gold : Jade;
                Box(i * .079f, h / 2, 0, .076f, h, .101f, cover);
                Box(i * .079f, h - .085f, .053f, .048f, .041f, .01f, Cream);
            }
        }
        else if (sign is "FIORI" or "LIMONE" or "OLIVA")
        {
            Post(0, .1f, 0, .116f, .23f, C("bf7045"), 7, .16f);
            for (int i = -1; i <= 1; i++)
            {
                float y = i == 0 ? .63f : .51f;
                Rod(V(0, .16f, 0), V(.125f * i, y, 0), .018f, Jade, 4);
                Oval(.125f * i, y, 0, .096f, .1f, .091f, i == slot ? Cream : Red, 5, 3);
            }
        }
        else if (sign is "VINO" or "RISTORANTE" or "MARINA")
        {
            for (int i = -1; i <= 1; i++)
            {
                Post(.16f * i, .168f, 0, .068f, .36f, i == 0 ? Walnut : Jade, 6);
                Post(.16f * i, .186f, 0, .073f, .099f, Cream, 6);
                Post(.16f * i, .4f, 0, .037f, .15f, Iron, 6);
                Post(.16f * i, .47f, 0, .038f, .055f, Red, 6);
            }
        }
        else
        {
            Post(0, .022f, 0, .27f, .043f, Cream, 8);
            for (int j = -1; j <= 1; j++) Oval(j * .128f, j == 0 ? .175f : .102f, 0, .118f, .088f, .103f, slot == 0 ? C("f2bf70") : C("df8344"), 7, 4);
        }
    }

    private void Bicycle(Color paint)
    {
        Solid(0, .62f, 0, 1.7f, 1.17f, .32f);
        foreach (int s in Signs)
        {
            var hub = V(.565f * s, .474f, 0);
            Vector3 Rim(int k) => hub + V(Sin(k * Tau / 20) * .35f, Cos(k * Tau / 20) * .35f, 0);
            for (int i = 0; i < 20; i++)
            {
                Rod(Rim(i), Rim(i + 1), .032f, Iron);
                if (i % 2 == 0) Rod(hub, Rim(i), .007f, Stone, 4);
            }
            Rod(hub, V(-.09f, .44f, 0), .029f, paint);
            Rod(hub, V(.38f * s, .92f, 0), .031f, paint);
        }
        Rod(V(-.38f, .92f, 0), V(.38f, .92f, 0), .033f, paint);
        Rod(V(-.38f, .92f, 0), V(-.09f, .44f, 0), .03f, paint);
        Rod(V(.38f, .92f, 0), V(-.09f, .44f, 0), .036f, paint);
        Rod(V(-.38f, .92f, 0), V(-.38f, 1.19f, 0), .024f, Iron);
        Rod(V(-.38f, 1.19f, -.26f), V(-.38f, 1.19f, .26f), .032f, Iron);
        Oval(.38f, 1, 0, .18f, .058f, .117f, Walnut);
        Rod(V(-.09f, .44f, -.034f), V(-.09f, .44f, .034f), .137f, Iron, 12);
        Taper(-.58f, 1.05f, 0, .218f, .28f, .29f, .32f, .38f, Wood);
    }

    private void Lifebuoy()
    {
        Vector3 Edge(int i) => V(.396f * Sin(i * Tau / 24), .91f + .396f * Cos(i * Tau / 24), -.156f);
        for (int i = 0; i < 24; i++) Rod(Edge(i), Edge(i + 1), .105f, i % 6 < 2 ? Cream : Red, 8);
    }
}
