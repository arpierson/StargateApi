using Microsoft.EntityFrameworkCore;
using Moq;
using StargateAPI.Business.Commands;
using StargateAPI.Tests.Setup;

namespace StargateAPI.Tests.UnitTests.Commands.Handlers;

public class UpdatePersonHandlerUnitTests : StargateAPITestBase
{

    private readonly UpdatePersonHandler _sut;
    private readonly Mock<UpdatePerson> _requestMock;

    public UpdatePersonHandlerUnitTests()
    {
        base.SetUpInMemoryDatabase();
        _sut = new UpdatePersonHandler(DbContext);
        _requestMock = new Mock<UpdatePerson>();
    }

    [Fact]
    public async Task UpdatePersonHandler_WhenGivenValidNames_ShouldUpdatePersonAndReturnUpdatePersonResult()
    {
        // Arrange
        var preSavePerson = DbContext.People.AsNoTracking().FirstOrDefault();
        var newName = "Frank DefinitelyNotInTheDatabaseWithThisMessOfALastName";

        _requestMock.Setup(x => x.OldName).Returns(preSavePerson.Name);
        _requestMock.Setup(x => x.NewName).Returns(newName);

        // Act
        var result = await _sut.Handle(_requestMock.Object, CancellationToken);

        // Assert
        var updatedPerson = DbContext.People.FirstOrDefault(x => x.Id == preSavePerson.Id);

        Assert.IsType<UpdatePersonResult>(result);
        Assert.NotEqual(default(int), result.Id);
        Assert.Equal(newName, updatedPerson.Name);
    }
}
