using Domain.ValueObjects;

namespace Domain.Entities;

public abstract class Entity
{
    public Entity(Uuid id, int createdAt)
    {
        this.Id = id;
        this.CreatedAt = createdAt;
    }

    public Uuid Id { get; private set; }

    public int CreatedAt { get; private set; }

    public string GetCreatedFromString()
    {
        return DateTimeOffset
            .FromUnixTimeSeconds(this.CreatedAt)
            .ToString("s");
    }
}
