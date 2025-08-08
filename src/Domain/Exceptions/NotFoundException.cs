namespace Domain.Exceptions;

public class NotFoundException : UserException
{
    public NotFoundException() : base() { }

    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string message, Exception innerException)
        : base(message, innerException)
    { }
}
