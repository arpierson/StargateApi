using Moq;
using StargateAPI.Business.Commands;
using StargateAPI.Tests.Setup;

namespace StargateAPI.Tests.UnitTests.Commands.Handlers;

public class CreatePersonHandlerUnitTests : StargateAPITestBase
{
    private readonly CreatePersonHandler _sut;
    private readonly Mock<CreatePerson> _requestMock;

    public CreatePersonHandlerUnitTests()
    {
        base.SetUpInMemoryDatabase();
        _sut = new CreatePersonHandler(DbContext);
        _requestMock = new Mock<CreatePerson>();
    }

    [Fact]
    public async Task CreatePersonHandler_WhenGivenValidName_ShouldAddPersonToDatabaseAndReturnCreatePersonResult()
    {
        // Arrange
        _requestMock.Setup(x => x.PersonName).Returns("Frank DefinitelyNotInTheDatabaseWithThisMessOfALastName");
        var initialPersonCount = DbContext.People.Count();

        // Act
        var result = await _sut.Handle(_requestMock.Object, CancellationToken);

        // Assert
        Assert.IsType<CreatePersonResult>(result);
        Assert.NotEqual(default(int), result.Id);
        Assert.Equal(initialPersonCount + 1, DbContext.People.Count());
    }
}
