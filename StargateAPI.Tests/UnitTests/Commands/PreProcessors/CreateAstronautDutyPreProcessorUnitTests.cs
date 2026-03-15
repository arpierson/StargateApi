using Microsoft.EntityFrameworkCore;
using Moq;
using StargateAPI.Business.Commands;
using StargateAPI.CustomExceptions;
using StargateAPI.Tests.Setup;

namespace StargateAPI.Tests.UnitTests.Commands.PreProcessors;

public class CreateAstronautDutyPreProcessorUnitTests : StargateAPITestBase
{
    private readonly CreateAstronautDutyPreProcessor _sut;
    private readonly Mock<CreateAstronautDuty> _requestMock;

    public CreateAstronautDutyPreProcessorUnitTests()
    {
        base.TearDownInMemoryDatabase();
        base.SetUpInMemoryDatabase();
        _sut = new CreateAstronautDutyPreProcessor(DbContext);
        _requestMock = new Mock<CreateAstronautDuty>();
    }

    [Fact]
    public async Task CreateAstronautDutyPreProcessor_WhenGivenNullRequest_ShouldThrowArgumentNullException()
    {
        // Act and Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.Process(null, CancellationToken));
    }

    [Fact]
    public async Task CreateAstronautDutyPreProcessor_WhenGivenNullPersonName_ShouldThrowArgumentNullException()
    {
        // Arrange
        string? nullName = null;
        _requestMock.Setup(x => x.PersonName).Returns(nullName);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Fact]
    public async Task CreateAstronautDutyPreProcessor_WhenGivenEmptyPersonName_ShouldThrowArgumentException()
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
    public async Task CreateAstronautDutyPreProcessor_WhenGivenOnlyWhitespacePersonName_ShouldThrowArgumentException(int numberOfWhitespaces)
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
    public async Task CreateAstronautDutyPreProcessor_WhenGivenNonexistenPersonName_ShouldThrowPersonNotFoundException()
    {
        // Arrange
        _requestMock.Setup(x => x.PersonName).Returns("Another MadUpNameThatBogusWillNotCreate");

        // Act and Assert
        await Assert.ThrowsAsync<PersonNotFoundException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Fact]
    public async Task CreateAstronautDutyPreProcessor_WhenGivenPreexistingAstronautDutyInfo_ShouldThrowDuplicateDutyException()
    {
        // Arrange
        var existingDuty = DbContext.AstronautDuties.AsNoTracking()
            .Include(x => x.Person)
            .FirstOrDefault();

        _requestMock.Setup(x => x.PersonName).Returns(existingDuty.Person.Name);
        _requestMock.Setup(x => x.Rank).Returns(existingDuty.Rank);
        _requestMock.Setup(x => x.DutyTitle).Returns(existingDuty.DutyTitle);
        _requestMock.Setup(x => x.DutyStartDate).Returns(existingDuty.DutyStartDate);

        // Act and Assert
        await Assert.ThrowsAsync<DuplicateDutyException>(() => _sut.Process(_requestMock.Object, CancellationToken));
    }

    [Fact]
    public async Task CreateAstronautDutyPreProcessor_WhenGivenExistingPersonName_ShouldReturnTaskDotCompletedTask()
    {
        // Arrange
        var existingName = DbContext.People.AsNoTracking().Select(x => x.Name).FirstOrDefault();
        _requestMock.Setup(x => x.PersonName).Returns(existingName);

        // Act and Assert
        Assert.True(_sut.Process(_requestMock.Object, CancellationToken).IsCompletedSuccessfully);
    }
}
