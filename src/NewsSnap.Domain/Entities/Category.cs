namespace NewsSnap.Domain.Entities;

public sealed class Category : Entity
{
    public string Name { get; private set; }

    private Category(string name) => Name = name;

    public static Category Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.", nameof(name));

        return new Category(name.Trim());
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Category name is required.", nameof(newName));

        Name = newName.Trim();
    }
}