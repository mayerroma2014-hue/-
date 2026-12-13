using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void Chapel(float span)
    {
        foreach (float y in new[] { .84f, 6f, 18.7f }) Box(0, y, .17f, span, .43f, .58f, Stone);
        for (int i = -1; i <= 1; i++)
        {
            float x = i * span * .314f;
            Rod(V(x, 14.4f, 0), V(x, 14.4f, .32f), 1.3f, Cream, 24);
            Box(x, 10.8f, .18f, 2.61f, 7.24f, .32f, Cream);
            Rod(V(x, 14.4f, .31f), V(x, 14.4f, .39f), .99f, Glass, 24);
            Box(x, 10.98f, .35f, 1.98f, 6.86f, .1f, Glass);
            Box(x, 11.38f, .46f, .097f, 7.78f, .14f, Stone);
            for (int j = 0; j < 4; j++) Box(x, 8.47f + j * 1.8f, .46f, 2.03f, .09f, .1f, Stone);
        }
        foreach (int s in Signs) Taper((span / 2 - .42f) * s, 9.35f, .5f, .9f, 18.7f, 1.7f, .57f, .87f, C("c4b39d", 5));
    }

    private void Cathedral()
    {
        _houses++;
        var marble = C("d3c5ae", 5);
        var copper = C("4e796e", 6);
        var roof = C("98553b", 4);
        Box(0, 10, -9, 31, 20, 45, marble, true);
        Taper(0, 22, -9, 32, 4, 46, .3f, 46, roof);
        Box(0, 12, -10, 43, 24, 14, marble, true);
        Taper(0, 25, -10, 44, 3, 15, 44, .3f, roof);
        At(0, 0, -10, 0, () =>
        {
            Post(0, 26, 0, 11.5f, 8, marble, 32);
            for (int i = 0; i < 24; i++)
            {
                float angle = i * Tau / 24;
                var p = Polar(angle, 11.47f);
                At(p.X, 0, p.Z, angle, () =>
                {
                    Box(0, 26.9f, 0, 1.62f, 4.9f, .52f, Cream);
                    Box(0, 26.9f, .27f, 1.08f, 4.34f, .16f, Glass);
                    Post(1.36f, 27, 0, .27f, 6.5f, Stone, 8);
                });
            }
            Post(0, 30.1f, 0, 12.23f, .83f, Stone, 48);
            Oval(0, 30.36f, 0, 11.73f, 14.9f, 11.73f, copper, 48, 32);
            for (int i = 0; i < 16; i++)
                for (int j = 0; j < 14; j++)
                {
                    Vector3 Rib(float t) => Polar(i * Tau / 16, 11.81f * Cos(t), 30.36f + 15 * Sin(t));
                    Rod(Rib(j * Half / 14), Rib((j + 1) * Half / 14), .16f, C("a0906b"));
                }
            Post(0, 45, 0, 2.55f, 1, Stone, 16);
            Post(0, 47, 0, 1.78f, 3, Glass, 12);
            Post(0, 50, 0, 2.15f, 3, copper, 16, .24f);
            Post(0, 52, 0, .11f, 2.4f, Gold);
            Oval(0, 53.3f, 0, .44f, .44f, .44f, Gold);
        });
        for (int i = -2; i <= 2; i++) At(i * 5.91f, 0, 15.9f, 0, () =>
        {
            Arch(5.91f, 6.4f, 4.8f, marble);
            At(0, 0, -2.44f, 0, () => Door(Walnut));
            Box(0, 9.43f, 0, 5.91f, .64f, 5.3f, Stone);
            Box(0, 13.49f, -1.46f, 5.91f, 7.61f, 2.46f, marble);
            Box(0, 13.38f, -.23f, 2.6f, 5.57f, .45f, Cream);
            Box(0, 13.38f, .04f, 2.21f, 5.13f, .11f, Glass);
            foreach (int s in Signs) Post(2.54f * s, 13.47f, .04f, .35f, 7.54f, Stone, 10);
        });
        Box(0, 17.42f, 14.6f, 31.25f, .7f, 4.38f, Cream);
        Taper(0, 20.5f, 14.6f, 31.7f, 5.5f, 4.1f, .05f, 4.1f, marble);
        Rod(V(0,20,16.57f), V(0,20,16.88f), 2.17f, Stone, 32);
        Rod(V(0,20,16.88f), V(0,20,17.02f), 1.77f, Glass, 32);
        for (int i = 0; i < 12; i++) Rod(V(0,20,17.05f), V(1.79f * Sin(i * Tau / 12),20 + 1.79f * Cos(i * Tau / 12),17.05f), .072f, Stone);
        foreach (int s in Signs)
        {
            At(21.5f * s, 0, -10, s * Half, () => Chapel(14));
            At(15.5f * s, 0, -24, s * Half, () => Chapel(13));
            At(15.5f * s, 0, 2, s * Half, () => Chapel(9));
            At(0, 0, -31.5f, Pi, () => At(s * 7.6f, 0, 0, 0, () => Chapel(15)));
            At(s * 17.3f, 0, 10.8f, 0, () =>
            {
                Box(0, 11, 0, 6.1f, 22, 6.1f, marble, true);
                for (int i = 0; i < 4; i++) At(0, 0, 2.52f, 0, () =>
                {
                    Box(0, 5.5f * (i + 1), -2.52f, 6.6f, .43f, 6.6f, Stone);
                    Box(0, i * 5.5f + 2.82f, .55f, 1.24f, 3.46f, .13f, Glass);
                });
                for (int i = 0; i < 4; i++) At(0, 0, 0, i * Half, () => At(0, 22, 2.6f, 0, () => Arch(6, 4.8f, .84f, marble)));
                Box(0, 30, 0, 6.76f, .75f, 6.76f, Cream);
                Post(0, 31, 0, 3.15f, 1.65f, Stone, 8);
                Post(0, 36, 0, 3.34f, 8.7f, copper, 8, .14f);
                Oval(0, 40.5f, 0, .38f, .38f, .38f, Gold);
            });
            for (int i = -3; i <= 3; i++) Cypress(25.5f * s, i * 10, Rand(10, 15));
            for (int i = 0; i < 3; i++)
            {
                Seat(s * 13, 22 + i * 7, -s * Half);
                Lamp(s * 16, 22 + i * 7);
                Tree(s * 20, 22 + i * 7, 8);
            }
        }
        At(0, 0, 30, 0, Fountain);
    }
}
