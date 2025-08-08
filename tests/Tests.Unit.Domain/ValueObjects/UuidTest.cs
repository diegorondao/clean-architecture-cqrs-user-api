using Domain.ValueObjects;
using Xunit;

namespace Tests.Unit.Domain.ValueObjects;

public class UuidTest
{
    [Fact]
    public void ShouldCreateAnInstanceOfTheUuidClass()
    {
        var company = "b62676be-a6f0-4bba-9ad2-e117826b6b36";
        var id = "0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6";

        var uuid = Uuid.Factory(company, "user", id);

        Assert.Equal(company, uuid.Company);
        Assert.Equal(id, uuid.Id);
    }

    [Fact]
    public void ShouldCreateAnInstanceOfTheUuidClassWithValidUuid()
    {
        var company = "b62676be-a6f0-4bba-9ad2-e117826b6b36";
        var id = "0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6";
        var context = "user";

        var uuid = Uuid.Factory(company, context, id);

        Assert.Equal(company, uuid.Company);
        Assert.Equal(id, uuid.Id);
        Assert.Equal($"{context}#{id}", uuid.ToString());
    }

    [Fact]
    public void ShouldCreateAnInstanceOfTheUuidClassWithValidUuidString()
    {
        var uuidString = "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6";

        var uuid = Uuid.Factory(uuidString);

        Assert.Equal("0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6", uuid.Id);
        Assert.Equal(uuidString, uuid.ToString());
    }

    [Theory]
    [InlineData("user#27ce7539-1a2c-4bfe-90f7-921363bc0eb2")]
    [InlineData("user#0a6cf4e0-b6c8-419f-843c-655c5dd45c7b")]
    [InlineData("user#c46fb8cd-602a-4098-85dd-5527ce7a5e2c")]
    [InlineData("user#93c03f3f-5c5c-4176-a00e-9b45cdb6f187")]
    [InlineData("user#c567fb89-df3b-4638-8a0f-6f1dde802314")]
    [InlineData("user#934a0abe-e84e-47c7-aadf-277aa1d3a17c")]
    public void ShouldCreateAnInstanceOfTheUuidClassWithValidUuidStrings(string uuidString)
    {
        var uuid = Uuid.Factory(uuidString);

        Assert.Equal(uuidString, uuid.ToString());
    }
}
