using Godot;

internal partial class PierWheel : MeshInstance3D
{
    private readonly System.Collections.Generic.List<MeshInstance3D> _cabins = new();
    private Basis _rest;
    private float _angle;

    public override void _Ready() => _rest = Basis;

    public void Hang(Mesh cabin, Vector3 position)
    {
        var car = new MeshInstance3D { Mesh = cabin, Position = position };
        _cabins.Add(car);
        AddChild(car);
    }

    public override void _Process(double delta)
    {
        float travel = (float)delta * Mathf.Tau / 148;
        _angle = Mathf.PosMod(_angle + travel, Mathf.Tau);
        Basis = _rest * new Basis(Vector3.Back, _angle);
        foreach (var car in _cabins) car.Rotation = Vector3.Forward * _angle;
    }
}
