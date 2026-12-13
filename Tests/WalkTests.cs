#if DEBUG
using Godot;
using System;

public partial class WalkTests : Node
{
    private int _checks;

    private void Check(bool pass, string description)
    {
        if (!pass) throw new InvalidOperationException(description);
        GD.Print($"OK: {description}");
        _checks++;
    }

    private void CheckPlans(CityPlan plan, int seed)
    {
        var same = new CityPlan(seed);
        Check(same.Blocks.Count == plan.Blocks.Count && same.Blocks.TrueForAll(b =>
            plan.Blocks.Exists(o => o.Bounds == b.Bounds && o.Zone == b.Zone && o.Seed == b.Seed &&
                System.Linq.Enumerable.SequenceEqual(b.Plots, o.Plots))), "Same seed recreates streets and buildings");
        Check(new CityPlan(seed + 1).Blocks[0].Bounds != plan.Blocks[0].Bounds, "New seed changes the street layout");
        for (int n = 0; n < 64; n++)
        {
            var layout = new CityPlan(1 + n * 137);
            if (layout.Market.Zone != District.Market || layout.Market.Depth < 36 || layout.Market.Width < 36 ||
                layout.Passage.Plots.Count == 0 || !layout.Blocks.Contains(layout.Market))
                throw new InvalidOperationException("Missing landmark site or passage");
            foreach (var block in layout.Blocks)
            {
                if (layout.Blocks.Exists(other => other != block && other.Bounds.Intersects(block.Bounds)))
                    throw new InvalidOperationException("Blocks overlap");
                foreach (var p in block.Plots)
                {
                    if (p.Depth < 7 || p.Width < 8 || Mathf.Abs(p.Z) - p.Depth / 2 < 2.49f ||
                        Mathf.Abs(p.X) + p.Width / 2 > block.Width / 2 - 4.99f ||
                        Mathf.Abs(p.Z) + p.Depth / 2 > block.Depth / 2 - 4.99f)
                        throw new InvalidOperationException("Plot encroaches on a street or courtyard");
                }
            }
        }
        Check(true, "64 layouts keep clear sidewalks, courtyards and separate blocks");
    }

    public override async void _Ready()
    {
        try
        {
            var city = GD.Load<PackedScene>("res://PortAzur.tscn").Instantiate<City>();
            AddChild(city);
            var walker = city.GetNode<Walker>("Walker");
            for (int i = 0; i < 15; i++) await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            Check(walker.IsOnFloor(), "Spawn above the square");
            bool Blocked(float x, float z, float dx, float dz, float y = .12f) =>
                walker.TestMove(new Transform3D(Basis.Identity, new Vector3(x, y, z)), new Vector3(dx, 0, dz));
            Check(Blocked(0, 8, 0, -7), "Fountain collision");
            Check(Blocked(0, 31, 12, 0), "Shop frontage collision");
            Check(Blocked(69, 9, 4, 0), "Quay guardrails outside bridge entrance");
            Check(Blocked(82, 0, 0, 8), "Bridge rail");
            Check(!Blocked(0, -57, 0, -180), "North bridge to the cathedral");
            Check(Blocked(0, -236, 0, -8), "Cathedral fountain");
            Check(!Blocked(65, 0, 346, 0), "East bridge to the outer promenade");
            Check(!Blocked(-65, 0, -346, 0), "West bridge to the outer promenade");
            Check(!Blocked(-410, -220, 820, 0), "Cross-town avenue");
            Check(Blocked(418, -220, 4, 0), "Mainland quay rail");
            void CheckPassage(Block block)
            {
                var p = block.Entry;
                var delta = (block.Rotated ? Vector3.Back : Vector3.Left) * (block.Width - 1);
                Check(!Blocked(p.X, p.Z, delta.X, delta.Z), $"{block.Zone}: clear walk through parcel from menu entrance");
            }
            CheckPassage(city.Plan.Market);
            CheckPassage(city.Plan.Passage);
            Check(!Blocked(172.5f, 82, 0, 32), "Pier opens onto the promenade");
            Check(Blocked(172.5f, 114, 0, 9), "Wheel platform is solid");
            Check(!Blocked(180, 82, 0, 65), "Pass the wheel to the sea overlook");
            Check(Blocked(172.5f, 146, 0, 6), "Pier end has railings");
            Check(!Blocked(112.5f, 82.7f, 58, 0), "Reach the wheel from the quayside viewpoint");
            var wheel = city.GetNode<PierWheel>("Streets/Ruota");
            var car = wheel.GetChild<MeshInstance3D>(0);
            var initial = car.GlobalPosition;
            wheel._Process(37);
            Check(wheel.GetChildCount() == 24 && car.GlobalPosition.DistanceTo(initial) > 30 &&
                car.GlobalBasis.Y.IsEqualApprox(Vector3.Up), "Wheel revolves with upright gondolas");
            Check(city.Plan.BuildingCount > 500, "Generated mainland contains hundreds of buildings");
            CheckPlans(city.Plan, city.CitySeed);
            Check(!Blocked(1.26f, 9, 0, 75), "Walk through flag street and the port arch to the pier");
            Check(!Blocked(0, -21, 0, -36), "Cross the fruit market");
            Check(!Blocked(-25, 0, -37, 0), "Western alley");
            Check(!Blocked(7, -6, 0, -10), "Town hall arcade");
            Check(!Blocked(28, 2.1f, 31, 0), "Garden path through the pavilion");
            Check(Blocked(0, 85, 0, 10), "Lighthouse collision");
            void Press(Key key) => walker._UnhandledInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = true });
            walker.Position = City.TowerDoor;
            Press(Key.E);
            Check(walker.Position == City.Lookout, "Enter the clock tower");
            Check(Blocked(0, City.Lookout.Z, 0, 2, City.Lookout.Y), "Balcony safety rail");
            Press(Key.E);
            Check(walker.Position == City.TowerDoor, "Exit the clock tower");
            Press(Key.T);
            Check(city.Evening, "Evening mode");
            Press(Key.R);
            Check(walker.Position.Z > 10, "Return to square");
            var old = city.Plan;
            city.Generate(402);
            for (int i = 0; i < 5; i++) await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            Check(city.Plan != old && city.CitySeed == 402 && city.Evening && walker.IsOnFloor(), "Regeneration preserves time and player support");
            Check(!Blocked(0, -57, 0, -180) && Blocked(82, 0, 0, 8), "Regenerated bridge and avenue are walkable");
            CheckPassage(city.Plan.Market);
            CheckPassage(city.Plan.Passage);
            GD.Print($"Passed {_checks} city checks");
            GetTree().Quit();
        }
        catch (Exception e)
        {
            GD.PushError(e.Message);
            GetTree().Quit(1);
        }
    }
}
#endif
