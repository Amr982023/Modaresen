namespace Modaresen.Domain.Entities;

public class Area
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;

    private Area() { }

    public Area(string name, string slug)
    {
        Name = name;
        Slug = slug;
    }
}
