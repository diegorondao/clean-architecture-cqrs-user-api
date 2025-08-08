using Amazon.DynamoDBv2.DataModel;
using Domain.Exceptions;
using Domain.ValueObjects;
using Infrastructure.Repositories.Dynamodb;
using MediatR;

namespace Application.Queries.GetUserByUuid;

public class GetUserByUuidQueryHandler : IRequestHandler<GetUserByUuidQuery, GetUserByUuidViewModel>
{
    private readonly IDynamoDBContext dynamodb;

    public GetUserByUuidQueryHandler(IDynamoDBContext dynamodb)
    {
        this.dynamodb = dynamodb;
    }

    public async Task<GetUserByUuidViewModel> Handle(GetUserByUuidQuery request, CancellationToken cancellationToken)
    {
        var uuid = Uuid.Factory(request.Uuid);
        var userByUuid = await this.dynamodb.LoadAsync<UserMapper>(
                uuid.ToString(),
                $"company#{uuid.Company}.user",
                cancellationToken
            );

        return userByUuid is not null
            ? new GetUserByUuidViewModel(
                request.Uuid,
                userByUuid.Name,
                userByUuid.Description,
                DateTimeOffset
                    .FromUnixTimeSeconds(userByUuid.CreatedAt)
                    .ToString("s")
            )
            : throw new NotFoundException($"User {request.Uuid} not found");

    }

}
