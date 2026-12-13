using Godot;
using static Godot.Mathf;

// A shared ground occlusion map keeps small props grounded in shadow and past the SSAO range.
internal sealed class ContactMap
{
    private const int Size = 1536;
    private const float Scale = Size / 220f;
    private readonly byte[] _pixels = new byte[Size * Size];

    public void Stamp(Transform3D transform, Vector3 size)
    {
        var p = transform.Origin;
        if (p.Y + size.Y / 2 < .27f || p.Y - size.Y / 2 > .4f) return;
        float reach = Clamp(size.Y * .24f, .45f, 2.4f);
        float extent = (Max(size.X, size.Z) * .72f + reach) * Scale;
        float cx = Size * .5f + p.X * Scale - .5f, cz = Size * .5f + p.Z * Scale - .5f;
        int left = Max(0, FloorToInt(cx - extent)), right = Min(Size - 1, CeilToInt(cx + extent));
        int top = Max(0, FloorToInt(cz - extent)), bottom = Min(Size - 1, CeilToInt(cz + extent));
        for (int z = top; z <= bottom; z++)
            for (int x = left; x <= right; x++)
            {
                var d = transform.Basis.Transposed() * new Vector3((x - cx) / Scale, 0, (z - cz) / Scale);
                var outside = new Vector2(Max(Abs(d.X) - size.X / 2, 0), Max(Abs(d.Z) - size.Z / 2, 0));
                float shade = 1 - Clamp(outside.Length() / reach, 0, 1);
                int index = z * Size + x;
                _pixels[index] = (byte)Max(_pixels[index], RoundToInt(shade * shade * 255));
            }
    }

    public ImageTexture Bake()
    {
        using var image = Image.CreateFromData(Size, Size, false, Image.Format.R8, _pixels);
        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }
}
