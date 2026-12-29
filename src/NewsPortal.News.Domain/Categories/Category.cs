using NewsPortal.News.Domain.Common;

namespace NewsPortal.News.Domain.Categories;

public class Category : SoftDeletableEntity
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 500;

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Slug Slug { get; private set; } = null!;
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }

    private Category() { }

    public static Category Create(string name, string? description, int displayOrder)
    {
        var category = new Category();
        category.Rename(name);
        category.ChangeSlug(Slug.FromTitle(name));
        category.ChangeDescription(description);
        category.ChangeDisplayOrder(displayOrder);
        return category;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Naziv rubrike je obavezan.");

        if (name.Trim().Length > NameMaxLength)
            throw new DomainException($"Naziv rubrike može imati najviše {NameMaxLength} znakova.");

        Name = name.Trim();
    }

    public void ChangeSlug(Slug slug) => Slug = slug;

    public void ChangeDescription(string? description)
    {
        if (description?.Length > DescriptionMaxLength)
            throw new DomainException($"Opis rubrike može imati najviše {DescriptionMaxLength} znakova.");

        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    public void ChangeDisplayOrder(int displayOrder)
    {
        if (displayOrder < 0)
            throw new DomainException("Redoslijed rubrike ne može biti negativan.");

        DisplayOrder = displayOrder;
    }
}
