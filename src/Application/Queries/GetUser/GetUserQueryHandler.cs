using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Domain.ValueObjects;
using Infrastructure.Repositories.Dynamodb;
using MediatR;

namespace Application.Queries.GetUser;

public class GetUserQueryHandler : IRequestHandler<GetUserQuery, IEnumerable<GetUserViewModel>>
{
    private readonly IDynamoDBContext dynamodb;

    public GetUserQueryHandler(IDynamoDBContext dynamodb)
    {
        this.dynamodb = dynamodb;
    }

    public async Task<IEnumerable<GetUserViewModel>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var users = await this.dynamodb.FromQueryAsync<UserMapper>(
            new QueryOperationConfig()
            {
                Filter = new QueryFilter("sk", QueryOperator.Equal, $"company#{request.Company}.user"),
                IndexName = "gs-sk-pk",
                CollectResults = true
            }
        ).GetRemainingAsync(cancellationToken);

        return users
            .Select(c => new GetUserViewModel(
                    Uuid.Factory(c.Pk).Id,
                    c.Name,
                    c.Description,
                    DateTimeOffset
                    .FromUnixTimeSeconds(c.CreatedAt)
                    .ToString("s")
                    ));
    }

}
