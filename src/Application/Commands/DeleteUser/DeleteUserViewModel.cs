namespace Application.Commands.DeleteUser;

public class DeleteUserViewModel
{
    public DeleteUserViewModel(string message)
    {
        this.Message = message;
    }

    public string Message { get; private set; }

}
