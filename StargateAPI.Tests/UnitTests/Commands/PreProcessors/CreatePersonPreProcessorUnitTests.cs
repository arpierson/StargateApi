using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using StargateAPI.Business.Commands;
using StargateAPI.CustomExceptions;
using StargateAPI.Tests.Setup;

namespace StargateAPI.Tests.UnitTests.Commands.PreProcessors;

public class CreatePersonPreProcessorUnitTests : StargateAPITestBase
{
    private readonly CreatePersonPreProcessor _sut;
    private readonly Mock<CreatePerson> _requestMock;
    private readonly Mock<ILogger<CreatePersonPreProcessor>> _mockLogger;

    public CreatePersonPreProcessorUnitTests()
    {
        base.TearDownInMemoryDatabase();
        base.SetUpInMemoryDatabase();

        _mockLogger = new Mock<ILogger<CreatePersonPreProcessor>>();
        _requestMock = new Mock<CreatePerson>();

        _sut = new CreatePersonPreProcessor(DbContext, _mockLogger.Object);
    }

    [Fact]
    public async Task CreatePersonPreProcessor_WhenGivenNullRequest_ShouldThrowArgumentNullException()
    {
        // Act and Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.Process(null, CancellationToken));
    }

    [Fact]
    public async Task CreatePersonPreProcessor_WhenGivenNullPersonName_ShouldThrowArgumentNullException()
    {
        // Arrange
        string? nullName = null;
        _requestMock.Setup(x => x.PersonName).Returns(nullName);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Fact]
    public async Task CreatePersonPreProcessor_WhenGivenEmptyPersonName_ShouldThrowArgumentException()
    {
        // Arrange
        _requestMock.Setup(x => x.PersonName).Returns(string.Empty);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(10)]
    public async Task CreatePersonPreProcessor_WhenGivenOnlyWhitespacePersonName_ShouldThrowArgumentException(int numberOfWhitespaces)
    {
        // Arrange
        var whitespaceString = "";

        for (var i = 0; i < numberOfWhitespaces; i++)
        {
            whitespaceString += " ";
        }

        _requestMock.Setup(x => x.PersonName).Returns(whitespaceString);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Fact]
    public async Task CreatePersonPreProcessor_WhenGivenPreexistingName_ShouldThrowPersonAlreadyExistsException()
    {
        // Arrange
        var duplicateName = DbContext.People.AsNoTracking().Select(x => x.Name).FirstOrDefault();
        _requestMock.Setup(x => x.PersonName).Returns(duplicateName);

        // Act and Assert
        await Assert.ThrowsAsync<PersonAlreadyExistsException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Theory]
    [InlineData("John UniqueLastName")]
    [InlineData("Pebbles Flinstone-Rubble")]
    [InlineData("IAm MakingThisUp")]
    public async Task CreatePersonPreProcessor_WhenGivenValidName_ShouldReturnTaskDotCompletedTask(string name)
    {
        // Arrange
        _requestMock.Setup(x => x.PersonName).Returns(name);

        // Act and Assert
        Assert.True(_sut.Process(_requestMock.Object, CancellationToken).IsCompletedSuccessfully);
    }
}
