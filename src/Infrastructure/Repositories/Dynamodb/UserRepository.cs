using Amazon.DynamoDBv2.DataModel;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Infrastructure.Repositories.Dynamodb;

public class UserRepository : IRepository<User>
{
    private readonly IDynamoDBContext dynamodb;

    public UserRepository(IDynamoDBContext dynamodb)
    {
        this.dynamodb = dynamodb;
    }

    public async Task<User> FindByUuid(Uuid uuid)
    {
        var item = await this.dynamodb.LoadAsync<UserMapper>(uuid.ToString(), $"company#{uuid.Company}.user");

        return item is not null
            ? new User(
                uuid,
                item.CreatedAt,
                item.Name,
                item.Description
            )
            : throw new NotFoundException($"User {uuid.Id} not found");
    }

    public async Task<User> Save(User user)
    {
        await this.dynamodb.SaveAsync(
            new UserMapper
            {
                Pk = user.Id.ToString(),
                Sk = $"company#{user.Id.Company}.user",
                Name = user.Name,
                Description = user.Description,
                CreatedAt = user.CreatedAt,
            });

        return user;
    }

    public async Task<bool> Delete(Uuid uuid)
    {
        await this.dynamodb.DeleteAsync<UserMapper>(uuid.ToString(), $"company#{uuid.Company}.user");

        return true;
    }

}
