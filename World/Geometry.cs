using Godot;
using System;
using System.Collections.Generic;
using static Godot.Mathf;

// One indexed surface per spatial group, rather than a node for each brick, leaf or railing.
internal abstract class Geometry(Node3D root, ShaderMaterial material)
{
    protected const float Half = Pi / 2;
    private readonly List<Vector3> vertices = new();
    private readonly List<Vector3> normals = new();
    private readonly List<Color> colors = new();
    private readonly List<int> indices = new();
    private readonly Random random = new(8709);
    private readonly Dictionary<string, Color> paint = new();
    private Transform3D frame = Transform3D.Identity;
    private StaticBody3D? body;
    private readonly ContactMap contacts = new();
    protected void BakeContacts() => material.SetShaderParameter("contacts", contacts.Bake());
    protected Node3D Root => root;
    protected int Triangles { get; private set; }
    protected int Colliders { get; private set; }
    protected static readonly int[] Signs = [-1, 1];
    protected float Rand(float min, float max) => min + (max - min) * random.NextSingle();
    protected int Pick(int count) => random.Next(count);
    protected T One<T>(params T[] values) => values[Pick(values.Length)];
    protected static Vector3 V(float x, float y, float z) => new(x, y, z);
    protected static Vector3 Polar(float angle, float radius, float y = 0) => new(Sin(angle) * radius, y, Cos(angle) * radius);
    protected Vector3 World(Vector3 p) => frame * p;
    protected static Color Tone(Color c, float amount) => new(c.R * amount, c.G * amount, c.B * amount, c.A);
    protected Color C(string hex, byte finish = 0)
    {
        if (!paint.TryGetValue(hex, out Color c)) paint[hex] = c = new Color(hex);
        c.A = finish / 255f;
        return c;
    }

    protected void At(float x, float y, float z, float turn, Action build)
    {
        var parent = frame;
        frame *= new Transform3D(new Basis(Vector3.Up, turn), new(x, y, z));
        build();
        frame = parent;
    }

    protected void Flush(string name, bool shadows = true)
    {
        if (vertices.Count == 0) return;
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = vertices.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = normals.ToArray();
        arrays[(int)Mesh.ArrayType.Color] = colors.ToArray();
        arrays[(int)Mesh.ArrayType.Index] = indices.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        var instance = new MeshInstance3D { Name = name, Mesh = mesh, MaterialOverride = material };
        if (!shadows) instance.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        root.AddChild(instance);
        if (body != null) instance.AddChild(body);
        body = null;
        Triangles += indices.Count / 3;
        vertices.Clear(); normals.Clear(); colors.Clear(); indices.Clear();
    }

    protected void Solid(float x, float y, float z, float w, float h, float d)
    {
        body ??= new StaticBody3D { Name = "Streetscape" };
        var position = new Transform3D(frame.Basis, World(V(x, y, z)));
        var size = V(w, h, d);
        contacts.Stamp(position, size);
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size },
            Transform = position
        });
        Colliders++;
    }

    protected void Label(string text, float x, float y, float z, float height, Color color, float range = 48)
    {
        color.A = 1;
        root.AddChild(new Label3D
        {
            Text = text,
            Transform = new(frame.Basis, World(V(x, y, z))),
            Modulate = color,
            PixelSize = height / 48,
            FontSize = 64,
            OutlineSize = 0,
            DoubleSided = false,
            VisibilityRangeEnd = range,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
        });
    }

    private void Vertex(Vector3 position, Vector3 normal, Color color)
    {
        vertices.Add(World(position)); normals.Add(normal); colors.Add(color);
    }

    // Author faces counterclockwise around the outward normal. Godot indices are clockwise.
    protected void Face(Vector3 a, Vector3 b, Vector3 c, Color color, Vector3? d = null)
    {
        var n = frame.Basis * (b - a).Cross(c - a).Normalized();
        int i = vertices.Count;
        Vertex(a, n, color); Vertex(b, n, color); Vertex(c, n, color);
        indices.Add(i); indices.Add(i + 2); indices.Add(i + 1);
        if (d is Vector3 last)
        {
            Vertex(last, n, color);
            indices.Add(i); indices.Add(i + 3); indices.Add(i + 2);
        }
    }

    protected void Box(float x, float y, float z, float w, float h, float d, Color color, bool solid = false)
    {
        Taper(x, y, z, w, h, d, w, d, color);
        if (solid) Solid(x, y, z, w, h, d);
    }

    protected void Taper(float x, float y, float z, float w, float h, float d, float topW, float topD, Color color)
    {
        float lo = y - h / 2, hi = y + h / 2;
        var a = V(x - w / 2, lo, z + d / 2); var b = V(x + w / 2, lo, z + d / 2);
        var c = V(x + w / 2, lo, z - d / 2); var e = V(x - w / 2, lo, z - d / 2);
        var f = V(x - topW / 2, hi, z + topD / 2); var g = V(x + topW / 2, hi, z + topD / 2);
        var j = V(x + topW / 2, hi, z - topD / 2); var k = V(x - topW / 2, hi, z - topD / 2);
        Face(a, b, g, color, f); Face(b, c, j, color, g); Face(c, e, k, color, j); Face(e, a, f, color, k);
        Face(f, g, j, color, k); Face(e, c, b, color, a);
    }

    protected void Post(float x, float y, float z, float radius, float height, Color color, int sides = 10, float? top = null)
        => Rod(V(x, y - height / 2, z), V(x, y + height / 2, z), radius, color, sides, top);

    protected void Rod(Vector3 a, Vector3 b, float r, Color color, int sides = 6, float? top = null)
    {
        var axis = (b - a).Normalized();
        var across = axis.Cross(Abs(axis.Z) > 0.98f ? Vector3.Right : Vector3.Back).Normalized();
        var side = axis.Cross(across);
        var u = across;
        for (int i = 1; i <= sides; i++)
        {
            float angle = Tau * i / sides;
            var v = across * Cos(angle) + side * Sin(angle);
            var p = a + u * r; var q = a + v * r; var s = b + v * (top ?? r); var t = b + u * (top ?? r);
            Face(p, q, s, color, t);
            Face(a, q, p, color); Face(b, t, s, color);
            u = v;
        }
    }

    protected void Oval(float x, float y, float z, float rx, float ry, float rz, Color color, int sides = 7, int rings = 4, float jitter = 0)
    {
        var center = V(x, y, z);
        Span<Vector3> prev = stackalloc Vector3[sides];
        Span<Vector3> row = stackalloc Vector3[sides];
        prev.Fill(center - Vector3.Up * ry);
        for (int j = 1; j <= rings; j++)
        {
            float t = Pi * j / rings - Half;
            for (int i = 0; i < sides; i++)
            {
                var p = Polar((i + (j % 2) * .35f) * Tau / sides, Cos(t), Sin(t));
                row[i] = j == rings ? center + Vector3.Up * ry : center + p * V(rx, ry, rz) * (jitter == 0 ? 1 : Rand(1 - jitter, 1 + jitter));
            }
            for (int i = 0; i < sides; i++)
            {
                int n = (i + 1) % sides;
                var c = jitter == 0 ? color : Tone(color, Rand(.95f, 1.04f));
                if (j > 1) Face(prev[i], prev[n], row[n], c);
                if (j < rings) Face(prev[i], row[n], row[i], c);
            }
            row.CopyTo(prev);
        }
    }
}
