using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;
using Moq;
using StargateAPI.Business.Commands;
using StargateAPI.Tests.Setup;

namespace StargateAPI.Tests.UnitTests.Commands.Handlers;

public class UpdatePersonHandlerUnitTests : StargateAPITestBase
{

    private readonly UpdatePersonHandler _sut;
    private readonly Mock<UpdatePerson> _requestMock;
    private readonly Mock<ILogger<UpdatePersonHandler>> _mockLogger;

    public UpdatePersonHandlerUnitTests()
    {
        base.TearDownInMemoryDatabase();
        base.SetUpInMemoryDatabase();

        _mockLogger = new Mock<ILogger<UpdatePersonHandler>>();
        _requestMock = new Mock<UpdatePerson>();

        _sut = new UpdatePersonHandler(DbContext, _mockLogger.Object);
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
        Assert.True(result.Success);
        Assert.Equal((int)HttpStatusCode.OK, result.ResponseCode);
    }

    [Fact]
    public async Task UpdatePersonHandler_WhenPersonDoesNotExist_ShouldReturnFalseyUpdatePersonResult()
    {
        // Arrange
        _requestMock.Setup(x => x.OldName).Returns("A TestNameThatDefinitelyDoesNotExist");
        _requestMock.Setup(x => x.NewName).Returns("Brad Bradson");

        // Act
        var result = await _sut.Handle(_requestMock.Object, CancellationToken);

        // Assert
        Assert.False(result.Success);
        Assert.Equal((int)HttpStatusCode.BadRequest, result.ResponseCode);
    }
}
