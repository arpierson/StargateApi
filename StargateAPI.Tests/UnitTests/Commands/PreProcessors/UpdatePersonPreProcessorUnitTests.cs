using Microsoft.Extensions.Logging;
using Moq;
using StargateAPI.Business.Commands;
using StargateAPI.CustomExceptions;
using StargateAPI.Tests.Setup;

namespace StargateAPI.Tests.UnitTests.Commands.PreProcessors;

public class UpdatePersonPreProcessorUnitTests : StargateAPITestBase
{

    private readonly UpdatePersonPreProcessor _sut;
    private readonly Mock<UpdatePerson> _requestMock;
    private readonly Mock<ILogger<UpdatePersonPreProcessor>> _mockLogger;

    public UpdatePersonPreProcessorUnitTests()
    {
        base.TearDownInMemoryDatabase();
        base.SetUpInMemoryDatabase();

        _mockLogger = new Mock<ILogger<UpdatePersonPreProcessor>>();
        _requestMock = new Mock<UpdatePerson>();

        _sut = new UpdatePersonPreProcessor(DbContext, _mockLogger.Object);
    }

    [Fact]
    public async Task UpdatePersonPreProcessor_WhenGivenNullRequest_ShouldThrowArgumentNullException()
    {
        // Act and Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.Process(null, CancellationToken));
    }

    [Fact]
    public async Task UpdatePersonPreProcessor_WhenGivenNullOldName_ShouldThrowArgumentNullException()
    {
        // Arrange
        string? nullName = null;
        _requestMock.Setup(x => x.OldName).Returns(nullName);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Fact]
    public async Task UpdatePersonPreProcessor_WhenGivenNullNewName_ShouldThrowArgumentNullException()
    {
        // Arrange
        string? nullName = null;
        _requestMock.Setup(x => x.OldName).Returns("A Testname");
        _requestMock.Setup(x => x.NewName).Returns(nullName);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Fact]
    public async Task UpdatePersonPreProcessor_WhenGivenEmptyOldName_ShouldThrowArgumentException()
    {
        // Arrange
        _requestMock.Setup(x => x.OldName).Returns(string.Empty);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Fact]
    public async Task UpdatePersonPreProcessor_WhenGivenEmptyNewName_ShouldThrowArgumentException()
    {
        // Arrange
        _requestMock.Setup(x => x.OldName).Returns("A TestName");
        _requestMock.Setup(x => x.NewName).Returns(string.Empty);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(10)]
    public async Task UpdatePersonPreProcessor_WhenGivenOnlyWhitespaceOldName_ShouldThrowArgumentException(int numberOfWhitespaces)
    {
        // Arrange
        var whitespaceString = "";

        for (var i = 0; i < numberOfWhitespaces; i++)
        {
            whitespaceString += " ";
        }

        _requestMock.Setup(x => x.OldName).Returns(whitespaceString);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(10)]
    public async Task UpdatePersonPreProcessor_WhenGivenOnlyWhitespaceNewName_ShouldThrowArgumentException(int numberOfWhitespaces)
    {
        // Arrange
        var whitespaceString = "";

        for (var i = 0; i < numberOfWhitespaces; i++)
        {
            whitespaceString += " ";
        }

        _requestMock.Setup(x => x.OldName).Returns("A TestName");
        _requestMock.Setup(x => x.NewName).Returns(whitespaceString);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Fact]
    public async Task UpdatePersonPreProcessor_WhenGivenNonexistentName_ShouldThrowPersonNotFoundException()
    {
        // Arrange
        _requestMock.Setup(x => x.OldName).Returns("A TestNameThatDefinitelyDoesNotExist");
        _requestMock.Setup(x => x.NewName).Returns("Brad Bradson");

        // Act and Assert
        await Assert.ThrowsAsync<PersonNotFoundException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }
}
