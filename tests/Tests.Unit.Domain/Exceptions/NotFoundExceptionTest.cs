using Domain.Exceptions;

namespace Tests.Unit.Domain.Exceptions;

public class NotFoundExceptionTest
{
    [Fact]
    public static async void ShouldCreateAnInstanceOfNotFoundException()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() => throw new NotFoundException("NotFoundException"));

        Assert.Equal("NotFoundException", exception.Message);
    }
}
