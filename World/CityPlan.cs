using Godot;
using System;
using System.Collections.Generic;
using static Godot.Mathf;

internal enum District { Marina, Borgo, Centro, Business, Park, Cathedral, Market }
internal readonly record struct Plot(float X, float Z, float Width, float Depth, int Floors, int Row, int End, int Style);
internal sealed record Block(Rect2 Bounds, District Zone, bool Rotated, int Seed, List<Plot> Plots)
{
    public float Width => Rotated ? Bounds.Size.Y : Bounds.Size.X;
    public float Depth => Rotated ? Bounds.Size.X : Bounds.Size.Y;
    public float EntryYaw => Rotated ? Pi : Pi / 2;
    public Vector3 Entry
    {
        get
        {
            var p = Bounds.GetCenter() + (Rotated ? Vector2.Up : Vector2.Right) * (Width / 2 - .5f);
            return new(p.X, .18f, p.Y);
        }
    }
}

// Roads are the gaps between parcels. The primary axes always meet the three bridges;
// secondary streets and lot divisions are independent of the random stream used for props.
internal sealed class CityPlan
{
    public const int Edge = 420, North = -438, Cross = -220, Canal = 95, Front = 85;
    public const int WestPoint = 175, EastPoint = 235, Cape = 250;
    public static readonly Rect2[] Land = [
        new(-Edge, North, Edge - Canal, Front - North),
        new(Canal, North, Edge - Canal, Front - North),
        new(-Canal, North, Canal * 2, -Front - North),
        new(-Edge, Front, Edge - Cape, WestPoint - Front),
        new(Cape, Front, Edge - Cape, EastPoint - Front)
    ];
    public readonly List<Block> Blocks = new();
    public Block Market { get; }
    public Block Passage { get; }
    public int BuildingCount { get; private set; }
    private readonly Random _streets;

    public CityPlan(int seed)
    {
        _streets = new(seed);
        foreach (int sign in new[] { -1, 1 })
        {
            float outer = sign < 0 ? -Edge + 9 : Canal + 9;
            float inner = sign < 0 ? -Canal - 2 : 8;
            Split(new(outer, North + 9, Edge - Canal - 18, Cross - North - 17));
            Split(new(outer, Cross + 8, Edge - Canal - 18, -Cross - 16));
            Split(new(outer, 8, Edge - Canal - 18, Front - 17));
            Split(new(sign < 0 ? -Edge + 9 : Cape + 9, Front, Edge - Cape - 18, (sign < 0 ? WestPoint : EastPoint) - Front - 9));
            Split(new(inner, Cross + 8, Canal - 6, -Front - Cross - 16));
            Split(new(sign < 0 ? -Canal - 2 : 43, North + 9, Canal - 41, Cross - North - 17));
            Split(new(sign < 0 ? -35 : 8, North + 9, 27, 104));
        }
        Add(new(-35, -316, 70, 88), District.Cathedral);

        // Reserve a whole parcel after subdivision so existing seed numbers keep their roads.
        var west = Blocks.FindAll(b => b.Bounds.End.X < -Canal && b.Bounds.End.Y < 0 && b.Depth >= 36);
        var site = System.Linq.Enumerable.MinBy(west, b => b.Bounds.GetCenter().DistanceTo(new(-215, -56)) + (b.Zone == District.Park ? 0 : 84))!;
        Market = site with { Zone = District.Market, Plots = [], Rotated = site.Bounds.Size.Y > site.Bounds.Size.X };
        Blocks[Blocks.IndexOf(site)] = Market;
        BuildingCount += 1 - site.Plots.Count;
        Passage = System.Linq.Enumerable.MinBy(Blocks.FindAll(b => b.Zone == District.Borgo), b =>
            b.Bounds.GetCenter().DistanceTo(new(-152, -35)) + (b.Depth > 51 ? 100 : 0))!;
    }

    private void Split(Rect2 area)
    {
        bool alongX = area.Size.X > area.Size.Y;
        float length = alongX ? area.Size.X : area.Size.Y;
        float road = _streets.Next(7, 12);
        if (length < 72 + road)
        {
            var p = area.GetCenter();
            float downtown = p.DistanceTo(new(196, -223));
            District zone = Min(area.Size.X, area.Size.Y) < 36 || _streets.Next(13) == 0 ? District.Park :
                downtown < 106 ? District.Business : p.Y > 5 ? District.Marina :
                p.X < -110 || p.Y < -340 ? District.Borgo : District.Centro;
            Add(area, zone);
            return;
        }
        float margin = Max(36, length * .34f);
        float cut = Round(Lerp(margin, length - road - margin, _streets.NextSingle()));
        var axis = alongX ? Vector2.Right : Vector2.Down;
        Split(new(area.Position, area.Size - axis * (length - cut)));
        Split(new(area.Position + axis * (cut + road), area.Size - axis * (cut + road)));
    }

    private void Add(Rect2 area, District zone)
    {
        int seed = _streets.Next();
        var rng = new Random(seed);
        bool turn = area.Size.Y > area.Size.X;
        if (Min(area.Size.X, area.Size.Y) > 39 && rng.Next(3) == 0) turn = !turn;
        var block = new Block(area, zone, zone != District.Cathedral && turn, seed, []);
        Blocks.Add(block);
        if (zone is District.Park or District.Cathedral) return;
        float span = block.Width - 10;
        bool offices = zone == District.Business;
        float alley = rng.Next(5, 9);
        float depth = Min((block.Depth - 10 - alley) / 2, offices ? 22 : 16);
        foreach (int s in new[] { -1, 1 })
        {
            float left = -span / 2;
            int lots = Max(1, FloorToInt(span / rng.Next(offices ? 18 : 10, offices ? 26 : 16)));
            for (int i = 0; i < lots; i++)
            {
                float right = i == lots - 1 ? span / 2 : span * ((i + 1f) / lots - .5f) + rng.NextSingle() * 1.6f - .8f;
                float setback = rng.NextSingle() * Min(1.7f, depth * .14f);
                int floors = zone switch
                {
                    District.Marina => rng.Next(3, 6),
                    District.Borgo => rng.Next(3, 7),
                    District.Business => rng.Next(7, 15) + (rng.Next(5) == 0 ? rng.Next(3, 10) : 0),
                    _ => rng.Next(5, 9)
                };
                int style = offices ? 3 : zone == District.Borgo ? rng.Next(2) : rng.Next(3);
                int end = lots == 1 ? 2 : i == 0 ? -s : i == lots - 1 ? s : 0;
                block.Plots.Add(new((left + right) / 2, s * (block.Depth / 2 - 5 - (depth + setback) / 2),
                    right - left, depth - setback, floors, s, end, style));
                left = right;
                BuildingCount++;
            }
        }
    }
}
