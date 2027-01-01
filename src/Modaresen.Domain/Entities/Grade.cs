namespace Modaresen.Domain.Entities;

public class Grade
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    /// <summary>primary | prep | secondary</summary>
    public string Stage { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }

    private Grade() { }

    public Grade(string name, string slug, string stage, int sortOrder)
    {
        Name = name;
        Slug = slug;
        Stage = stage;
        SortOrder = sortOrder;
    }
}
