using Godot;
using System;
using System.Collections.Generic;
using static Godot.Mathf;

// One indexed surface per spatial group, rather than a node for each brick, leaf or railing.
internal abstract class Geometry(Node3D root, ShaderMaterial material)
{
    protected const float Half = Pi / 2;
    private sealed class Surface
    {
        public readonly List<Vector3> Vertices = new(), Normals = new();
        public readonly List<Color> Colors = new();
        public readonly List<Vector2> Uvs = new();
        public readonly List<int> Indices = new();

        public ArrayMesh MakeMesh()
        {
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = Vertices.ToArray();
            arrays[(int)Mesh.ArrayType.Normal] = Normals.ToArray();
            arrays[(int)Mesh.ArrayType.Color] = Colors.ToArray();
            arrays[(int)Mesh.ArrayType.TexUV] = Uvs.ToArray();
            arrays[(int)Mesh.ArrayType.Index] = Indices.ToArray();
            var mesh = new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            Vertices.Clear(); Normals.Clear(); Colors.Clear(); Uvs.Clear(); Indices.Clear();
            return mesh;
        }
    }
    private Surface surface = new();
    private readonly Surface detail = new();
    private readonly Dictionary<string, ArrayMesh> models = new();
    private readonly Dictionary<(string Model, int X, int Z, int Range, int Start), List<Transform3D>> batches = new();
    private Random random = new(8709);
    protected void Seed(int seed) => random = new Random(seed);
    protected bool Modelling { get; private set; }
    private readonly Dictionary<string, Color> paint = new();
    private Transform3D frame = Transform3D.Identity;
    private StaticBody3D? body;
    private readonly ContactMap contacts = new();
    protected void BakeContacts()
    {
        material.SetShaderParameter("contact_span", ContactMap.Span);
        material.SetShaderParameter("contacts", contacts.Bake());
    }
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
        if (surface.Vertices.Count == 0) return;
        Triangles += surface.Indices.Count / 3 + detail.Indices.Count / 3;
        var instance = new MeshInstance3D { Name = name, Mesh = surface.MakeMesh(), MaterialOverride = material };
        if (!shadows) instance.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        root.AddChild(instance);
        if (body != null) instance.AddChild(body);
        body = null;
        if (detail.Vertices.Count > 0)
            instance.AddChild(new MeshInstance3D { Name = "StreetDetail", Mesh = detail.MakeMesh(), MaterialOverride = material, VisibilityRangeEnd = 155 });
    }

    protected void Nearby(Action build)
    {
        var original = surface;
        surface = detail;
        build();
        surface = original;
    }

    protected void Repeat(string key, int range, Action model, float scale = 1, int start = 0)
        => Repeat(key, range, model, Vector3.One * scale, start);

    protected Transform3D Frame => frame;
    protected ArrayMesh Model(string key, Action build)
    {
        if (models.TryGetValue(key, out var existing)) return existing;
        var original = (surface, frame, random);
        Modelling = true;
        surface = new Surface();
        frame = Transform3D.Identity;
        int seed = 17;
        foreach (char c in key) seed = unchecked(seed * 31 + c);
        Seed(seed);
        build();
        Triangles += surface.Indices.Count / 3;
        var mesh = surface.MakeMesh();
        mesh.SurfaceSetMaterial(0, material);
        models[key] = mesh;
        (surface, frame, random) = original;
        Modelling = false;
        return mesh;
    }

    protected void Repeat(string key, int range, Action model, Vector3 scale, int start = 0)
    {
        Model(key, model);
        var cell = (key, FloorToInt(frame.Origin.X / 92), FloorToInt(frame.Origin.Z / 92), range, start);
        if (!batches.TryGetValue(cell, out var list)) batches[cell] = list = new();
        list.Add(new Transform3D(frame.Basis * Basis.FromScale(scale), frame.Origin));
    }

    protected void FlushModels()
    {
        foreach (var (cell, transforms) in batches)
        {
            var mesh = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = models[cell.Model], InstanceCount = transforms.Count };
            for (int i = 0; i < transforms.Count; i++) mesh.SetInstanceTransform(i, transforms[i]);
            root.AddChild(new MultiMeshInstance3D
            {
                Name = cell.Model, Multimesh = mesh,
                VisibilityRangeBegin = cell.Start, VisibilityRangeEnd = cell.Range
            });
        }
    }

    protected void Solid(float x, float y, float z, float w, float h, float d)
    {
        if (Modelling) return;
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

    private void Vertex(Vector3 position, Vector3 normal, Color color, Vector2 uv = default)
    {
        surface.Vertices.Add(World(position)); surface.Normals.Add(normal); surface.Colors.Add(color); surface.Uvs.Add(uv);
    }

    protected void Panel(float width, float bottom, float height, float z, int columns, int rows, Color color)
    {
        var normal = frame.Basis.Z;
        int i = surface.Vertices.Count;
        Vertex(V(-width / 2, bottom, z), normal, color, new(0, 0));
        Vertex(V(width / 2, bottom, z), normal, color, new(columns, 0));
        Vertex(V(width / 2, bottom + height, z), normal, color, new(columns, rows));
        Vertex(V(-width / 2, bottom + height, z), normal, color, new(0, rows));
        surface.Indices.AddRange([i, i+2, i+1, i, i+3, i+2]);
    }

    // Author faces counterclockwise around the outward normal. Godot indices are clockwise.
    protected void Face(Vector3 a, Vector3 b, Vector3 c, Color color, Vector3? d = null)
    {
        var n = frame.Basis * (b - a).Cross(c - a).Normalized();
        int i = surface.Vertices.Count;
        var indices = surface.Indices;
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
