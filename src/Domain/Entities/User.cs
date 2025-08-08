using Domain.ValueObjects;

namespace Domain.Entities;

public class User : Entity
{
    public User(Uuid id, int createdAt, string name, string description)
        : base(id, createdAt)
    {
        this.Name = name;
        this.Description = description;
    }

    public string Name { get; set; }

    public string Description { get; set; }

}
