public class Restangle
{
    public int Width { get; set; }
    public int Height { get; set; }
    public string? Color { get; set; }
    public Restangle(int width, int height, string color)
    {
        Width = width;
        Height = height;
        Color = color;
    }
    public int GetArea()
    {
        return Width * Height;
    }
    public int GetPerimeter()
    {
        return 2 * (Width + Height);
    }
}

