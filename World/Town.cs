using Godot;
using static Godot.Mathf;

internal sealed partial class Town(Node3D root, ShaderMaterial paint) : Geometry(root, paint)
{
    private Color Cream => C("fff1d1");
    private Color Stone => C("e6cda8");
    private Color Iron => C("253e44");
    private Color Wood => C("aa6038");
    private Color Walnut => C("673b2c");
    private Color Jade => C("26716a");
    private Color Gold => C("e6ab42");
    private Color Red => C("d54c34");
    private Color Glass => C("426478", 7);
    private Color Bulb => C("ffe9ab", 9);
    private Color Water => C("55c5b8", 10);
    private Color Flower => One(C("ee3b67"), C("f55136"), C("ffba32"), C("fff1ce"));
    private int _houses, _trees, _cars;

    public void Build(CityPlan plan)
    {
        Hills();
        Box(0, -1, 0, 142, 2, 130, C("918580", 2), true);
        foreach (int side in Signs)
        {
            Box(side * 67.85f, -.51f, 0, 6.3f, 1.22f, 130, C("d2bda4", 1));
            Box(0, -.51f, side * 61.96f, 129.4f, 1.22f, 6.08f, C("d2bda4", 1));
            Box(side * 70, -1, 0, 2, 2.1f, 130, C("af937a", 5));
            Box(0, -1, side * 64, 140, 2.1f, 2, C("af937a", 5));
        }
        Flush("Island");
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                At(i * 46, 0, j * 42, 0, () =>
                {
                    Pavement(i, j);
                    if (i == 0 && j == 0) Piazza();
                    else if (i == 1 && j == 0) Gardens();
                    else if (i == 0) Lane(j);
                    else Quarter(i, j);
                    Flush("Block");
                });
            }
        Streets();
        Harbour();
        Mainland(plan);
        FlushModels();
        BakeContacts();
        GD.Print($"Port Azur: {plan.Blocks.Count + 9} blocks, {_houses} buildings, {_trees} trees, {_cars} parked cars, {Colliders} colliders, {Triangles} unique triangles.");
    }

    private void Pavement(int i, int j)
    {
        float w = i == 0 ? 19.25f : 18.75f;
        float d = j == 0 ? 17.35f : 16.95f;
        Box(0, .048f, 0, w * 2, .096f, d * 2, C(i == 0 && j == 0 ? "e9d1ae" : "cebbab", 1));
        // A single uninterrupted collision floor beneath shallow visual kerbs avoids camera bumps.
        foreach (int s in Signs)
        {
            for (int k = -16; k <= 16; k++) Box(w * s, .062f, k, .24f, .124f, .986f, Tone(Stone, Rand(.91f, 1)));
            for (int k = -18; k <= 18; k++) Box(k, .062f, d * s, .986f, .124f, .24f, Tone(Stone, Rand(.91f, 1)));
        }
    }

    private void Quarter(int i, int j)
    {
        foreach (int row in Signs)
        {
            float z = row * 8.35f;
            for (int k = -1; k <= 1; k++)
            {
                float depth = Rand(10.25f, 11.65f);
                int floors = (j < 0 ? 3 : 2) + Pick(3);
                At(k * 10.5f, 0, z, row < 0 ? Pi : 0, () => House(10.46f, depth, floors, k * row, j == 0));
            }
        }
        if (i == -1 && j == 0)
        {
            for (int k = -1; k <= 1; k++)
            {
                At(k * 10.5f, 0, 0, Half, () => Garland(5.9f, 6.5f));
                At(k * 10.5f + 2, 0, 1.7f, Pi, () => CafeTable(false));
                Pot(k * 10.5f - 3, -1.79f, 1.1f);
            }
        }
        else
        {
            foreach (int s in Signs)
            {
                At(5 * s, 0, 1.5f * s, s > 0 ? Pi : 0, () => Bench());
                Tree(-2 * s, 1.4f * s, 4.9f, true);
                Pot(s * 13, 1.4f * s, .87f);
            }
        }
    }

    private void Lane(int j)
    {
        float gap = j > 0 ? 4.6f : 6.6f;
        foreach (int side in Signs)
        {
            for (int k = -1; k <= 1; k++)
            {
                float d = 15.7f - gap;
                At(side * (gap + d / 2), 0, k * 9.32f, -side * Half, () => House(9.3f, d, 3 + Pick(2), side * k, true));
            }
            for (int k = -1; k <= 1; k++)
            {
                if (j < 0) At(side * 4.75f, 0, k * 8.5f, -side * Half, () => Stall(k + 1));
                else if (side == 1) At(3, 0, k * 8.5f, -Half, () => CafeTable(k != 0));
                else At(-3, 0, k * 8.5f, 0, () => FlowerBox(2.1f));
            }
        }
        for (int k = -2; k <= 2; k++) At(0, 0, k * 5.7f, 0, () => Garland(2 * gap, k % 2 == 0 ? 6.5f : 5.9f));
        if (j > 0)
        {
            At(0, 0, 11.9f, 0, () =>
            {
                Arch(9.22f, 4.8f, 3.4f, C("f4b976", 3));
                Box(0, 8.4f, 0, 9.3f, .38f, 3.75f, Cream);
                Taper(0, 9.16f, 0, 9.55f, 1.2f, 3.98f, 6, .1f, C("be5934", 4));
                foreach (int s in Signs) At(0, 0, 1.72f * s, s < 0 ? Pi : 0, () =>
                {
                    Box(0, 6.9f, 0, 5.35f, 1.03f, .16f, Jade);
                    Label("P O R T   A Z U R", 0, 6.9f, .1f, .46f, Cream);
                });
            });
        }
    }

    private void Streets()
    {
        foreach (int s in Signs)
        {
            for (int j = -1; j <= 1; j++)
            {
                At(s * 23, 0, j * 42, 0, () => Avenue(13));
                At(j * 46, 0, s * 21, Half, () => Avenue(15));
            }
            foreach (int other in Signs) At(23 * s, 0, 21 * other, 0, () =>
            {
                for (int i = -3; i <= 3; i++)
                    foreach (int end in Signs)
                    {
                        Box(i * .94f, .014f, 6 * end, .55f, .018f, 2.15f, C("efe4c8"));
                        Box(6 * end, .014f, i * .94f, 2.15f, .018f, .55f, C("efe4c8"));
                    }
                At(-4.8f * s, 0, -4.7f * other, 0, () => Directions(s));
                At(4.8f * s, 0, 4.7f * other, 0, () => Bin());
            });
            Flush("Streets");
        }
    }

    private void Avenue(int span)
    {
        int side = One(1, -1);
        for (int k = -1; k <= 1; k++)
        {
            foreach (int s in Signs)
            {
                int track = s * 5;
                float z = span * k;
                if (k == 0) Lamp(track, -5);
                else Tree(track, z, Rand(5.3f, 7.3f));
                At(track, 0, z + 3 * s, 0, () => Bollard());
            }
            // Keep pedestrian streets aligned with gaps between the parked cars.
            if (k == 0 || Pick(2) == 0) At(side * 2.38f, 0, k == 0 ? 4.5f : k * 10, side > 0 ? Pi : 0, Car);
            Box(0, .013f, k * 9, .095f, .014f, 2.6f, C("ddc590"));
        }
        Flush("Boulevard");
    }
}
