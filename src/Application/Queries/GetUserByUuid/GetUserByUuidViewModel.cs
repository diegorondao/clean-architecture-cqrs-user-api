namespace Application.Queries.GetUserByUuid;

public class GetUserByUuidViewModel
{
    public GetUserByUuidViewModel(string id, string name, string description, string createdAt)
    {
        this.Id = id;
        this.Name = name;
        this.Description = description;
        this.CreatedAt = createdAt;
    }

    public string Id { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public string CreatedAt { get; private set; }

}
