namespace Modaresen.Domain.Entities;

public class Subject
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;

    private Subject() { }

    public Subject(string name, string slug)
    {
        Name = name;
        Slug = slug;
    }
}
