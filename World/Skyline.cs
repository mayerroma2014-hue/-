using Godot;
using static Godot.Mathf;

internal sealed partial class Town
{
    private void HighRise(Plot lot)
    {
        float w = lot.Width, d = lot.Depth;
        int profile = Pick(3);
        var stone = profile switch { 0 => C("dec9a4", 5), 1 => C("e2dcd0"), _ => C("ba8d62") };
        var glass = C(One("388680", "4d7284", "547e86", "436c79"), 14);
        Box(0, 2.08f, 0, w, 4.16f, d, Iron);
        foreach (int s in Signs)
        {
            At(0, 0, s * d / 2, s > 0 ? 0 : Pi, () => GroundFloor(w, glass, true, false, s < 0, true));
            At(s * w / 2, 0, 0, s * Half, () =>
            {
                if (lot.End == s || lot.End == 2) GroundFloor(d, glass, true, false, false, true);
                else Panel(d, .33f, 3.52f, .035f, 4, 1, glass);
            });
        }
        float floor = 4.18f;
        void Tier(float width, float depth, int floors, bool podium)
        {
            float height = floors * 3.25f;
            Box(0, floor, 0, width + .48f, .48f, depth + .46f, stone);
            for (int i = 0; i < 4; i++)
            {
                float span = i % 2 == 0 ? width : depth;
                At(0, floor, 0, i * Half, () => At(0, 0, (i % 2 == 0 ? depth : width) / 2, 0, () =>
                {
                    int bays = Max(3, RoundToInt(span / (podium ? 3.22f : 2.03f)));
                    Panel(span, 0, height, 0, bays, floors, glass);
                    if (profile == 1 && !podium)
                    {
                        for (int k = 1; k < floors; k++) Box(0, 3.25f * k, .22f, span + .84f, .37f, .59f, stone);
                    }
                    else for (int k = 0; k <= bays; k++)
                    {
                        float x = span * (k / (float)bays - .5f);
                        bool pier = podium || profile == 0 && k % 3 == 0;
                        Box(x, height / 2, .14f, pier ? .48f : .132f, height + .36f, pier ? .55f : .41f, stone);
                    }
                    if (!podium) return;
                    Box(0, height + .43f, -.19f, span, .62f, .46f, stone);
                    for (float x = -span / 2 + 1; x < span / 2 - .5f; x += 2.1f)
                        At(x, height + .63f, -.45f, 0, () => Repeat("RoofGarden", 296, RoofGarden));
                }));
            }
            floor += height;
            Box(0, floor, 0, width + .92f, .39f, depth + .92f, stone);
            Box(0, floor - .32f, 0, width + .64f, .19f, depth + .64f, Iron);
        }
        Tier(w, d, 2, true);
        w -= Min(4.5f, w * .24f);
        d -= Min(3.9f, d * .28f);
        int crown = lot.Floors >= 11 ? 3 : 1;
        Tier(w, d, lot.Floors - 3 - crown, false);
        Tier(w * .78f, d * .77f, crown, false);
        if (profile == 0)
        {
            Taper(0, floor + 3.35f, 0, w * .72f, 6.6f, d * .75f, w * .37f, d * .43f, C("477a76"));
            Box(0, floor + 6.6f, 0, w * .41f, .48f, d * .47f, Gold);
            Post(0, floor + 11, 0, .47f, 9, stone, 8, .075f);
            Oval(0, floor + 15.5f, 0, .17f, .31f, .17f, Bulb);
        }
        else
        {
            Box(0, floor + 1.61f, 0, w * .49f, 3.24f, d * .5f, Glass);
            Box(0, floor + 3.32f, 0, w * .56f, .31f, d * .6f, stone);
            for (int i = -3; i <= 3; i++) Box(w * .082f * i, floor + 1.51f, d * .26f, .12f, 3.4f, .23f, stone);
        }
    }

    private void RoofGarden()
    {
        for (int i = 0; i < 6; i++)
            Oval(i * .33f - .81f, .32f, 0, .61f, Rand(.5f, 1.22f), .68f, Tone(C("56763a", 16), Rand(.77f, 1.26f)), 6, 4, .31f);
    }
}
