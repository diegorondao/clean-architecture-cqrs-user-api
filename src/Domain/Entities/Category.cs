using Domain.ValueObjects;

namespace Domain.Entities;

public class Category : Entity
{
    public Category(Uuid id, int createdAt, string description)
        : base(id, createdAt)
    {
        this.Description = description;
    }

    public string Description { get; set; }

}
