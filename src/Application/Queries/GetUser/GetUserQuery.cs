using MediatR;

namespace Application.Queries.GetUser;

public class GetUserQuery : IRequest<IEnumerable<GetUserViewModel>>
{
    public GetUserQuery(string company)
    {
        this.Company = company;
    }

    public string Company { get; private set; }

}
