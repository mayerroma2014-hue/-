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
            Check(Blocked(69, 4, 4, 0), "Quay guardrails");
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
