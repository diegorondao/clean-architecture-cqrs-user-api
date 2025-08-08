using MediatR;

namespace Application.Queries.GetUserByUuid;

public class GetUserByUuidQuery : IRequest<GetUserByUuidViewModel>
{
    public GetUserByUuidQuery(string uuid)
    {
        this.Uuid = uuid;
    }

    public string Uuid { get; private set; }

}
