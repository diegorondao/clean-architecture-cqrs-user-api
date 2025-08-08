using Amazon.DynamoDBv2.DataModel;
using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Infrastructure.Repositories.Dynamodb;

public class CategoryRepository : IRepository<Category>
{
    private readonly IDynamoDBContext dynamodb;

    public CategoryRepository(IDynamoDBContext dynamodb)
    {
        this.dynamodb = dynamodb;
    }

    public Task<Category> FindByUuid(Uuid uuid)
    {
        throw new NotImplementedException();
    }

    public async Task<Category> Save(Category category)
    {
        await this.dynamodb.SaveAsync(
            new CategoryMapper
            {
                Pk = category.Id.ToString(),
                Sk = $"company#{category.Id.Id}.category",
                Description = category.Description,
                CreatedAt = category.CreatedAt,
            });

        return category;
    }

    public async Task<bool> Delete(Uuid uuid)
    {
        await this.dynamodb.DeleteAsync<CategoryMapper>(uuid.ToString());

        return true;
    }

}
