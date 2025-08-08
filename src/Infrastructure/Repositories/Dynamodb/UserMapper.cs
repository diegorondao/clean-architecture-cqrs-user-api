using Amazon.DynamoDBv2.DataModel;

namespace Infrastructure.Repositories.Dynamodb;

[DynamoDBTable("clean-architecture-cqrs-user-api")]
public class UserMapper
{
    [DynamoDBHashKey("pk")]
    public string Pk { get; set; } = string.Empty;

    [DynamoDBRangeKey("sk")]
    public string Sk { get; set; } = string.Empty;

    [DynamoDBProperty("name")]
    public string Name { get; set; } = string.Empty;

    [DynamoDBProperty("description")]
    public string Description { get; set; } = string.Empty;

    [DynamoDBProperty("createAt")]
    public int CreatedAt { get; set; }

}
