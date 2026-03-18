using System.Net;
using Castle.Components.DictionaryAdapter.Xml;
using Castle.Core.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using StargateAPI.Business.Commands;
using StargateAPI.Constants;
using StargateAPI.Tests.Setup;

namespace StargateAPI.Tests.UnitTests.Commands.Handlers;

public class CreateAstronautDutyHandlerUnitTests : StargateAPITestBase
{
    private readonly CreateAstronautDutyHandler _sut;
    private readonly Mock<CreateAstronautDuty> _requestMock;
    private readonly Mock<ILogger<CreateAstronautDutyHandler>> _mockLogger;

    public CreateAstronautDutyHandlerUnitTests()
    {
        base.TearDownInMemoryDatabase();
        base.SetUpInMemoryDatabase();

        _mockLogger = new Mock<ILogger<CreateAstronautDutyHandler>>();
        _requestMock = new Mock<CreateAstronautDuty>();

        _sut = new CreateAstronautDutyHandler(DbContext, _mockLogger.Object);
    }

    [Fact]
    public async Task CreateAstronautDutyHandler_InsertNewAstronautDutyAsync_WhenGivenNewDutyForPersonThatAlreadyHasOne_ShouldAddRowAndUpdateEndDateToOldDuty()
    {
        // Arrange 
        var currentDutyCount = DbContext.AstronautDuties.Count();
        var newRank = "A new rank";
        var newTitle = "A new title";

        var existingDuty = DbContext.AstronautDuties
            .AsNoTracking()
            .Where(x => x.DutyEndDate == null)
            .Include(x => x.Person)
            .FirstOrDefault();

        _requestMock.Setup(x => x.PersonName).Returns(existingDuty.Person.Name);
        _requestMock.Setup(x => x.PersonId).Returns(existingDuty.PersonId);
        _requestMock.Setup(x => x.Rank).Returns(newRank);
        _requestMock.Setup(x => x.DutyTitle).Returns(newTitle);
        _requestMock.Setup(x => x.DutyStartDate).Returns(DateTime.Now);

        // Act
        var result = await _sut.InsertNewAstronautDutyAsync(_requestMock.Object, CancellationToken);

        var updatedExistingDuty = DbContext.AstronautDuties
            .AsNoTracking()
            .Where(x => x.Id == existingDuty.Id)
            .FirstOrDefault();

        var newDuty = DbContext.AstronautDuties
            .AsNoTracking()
            .Include(x => x.Person)
            .Where(x => x.Person.Name == existingDuty.Person.Name && x.DutyEndDate == null)
            .FirstOrDefault();

        // Assert
        Assert.Equal(currentDutyCount + 1, DbContext.AstronautDuties.Count());
        Assert.NotNull(updatedExistingDuty.DutyEndDate);
        Assert.Equal(newRank, newDuty.Rank);
        Assert.Equal(newTitle, newDuty.DutyTitle);
    }

    [Fact]
    public async Task CreateAstronautDutyHandler_UpsertAstronautDetailAsync_WhenGivenNewDutyIdForExistingAstronaut_ShouldUpdatePersonAstronautDetails()
    {
        // Arrange 
        var currentDutyCount = DbContext.AstronautDuties.Count();
        var newRank = "A new rank";

        var existingDuty = DbContext.AstronautDuties
            .AsNoTracking()
            .Where(x => x.DutyEndDate == null)
            .Include(x => x.Person)
            .FirstOrDefault();

        var preSaveAstronautDetails = DbContext.AstronautDetails
            .AsNoTracking()
            .Where(x => x.PersonId == existingDuty.PersonId)
            .FirstOrDefault();

        _requestMock.Setup(x => x.PersonName).Returns(existingDuty.Person.Name);
        _requestMock.Setup(x => x.PersonId).Returns(existingDuty.PersonId);
        _requestMock.Setup(x => x.Rank).Returns(newRank);
        _requestMock.Setup(x => x.DutyTitle).Returns(DutyTitles.RETIRED);
        _requestMock.Setup(x => x.DutyStartDate).Returns(DateTime.Now);

        var newDutyId = await _sut.InsertNewAstronautDutyAsync(_requestMock.Object, CancellationToken);

        // Act
        await _sut.UpsertAstronautDetailAsync(_requestMock.Object, newDutyId, CancellationToken);

        // Assert
        var postSaveAstronautDetails = DbContext.AstronautDetails
            .AsNoTracking()
            .Where(x => x.PersonId == existingDuty.PersonId)
            .Include(x => x.AstronautDuty)
            .FirstOrDefault();

        Assert.Equal(newDutyId, postSaveAstronautDetails.CurrentDutyId);
        Assert.NotNull(postSaveAstronautDetails.CareerEndDate);
        Assert.Equal(DutyTitles.RETIRED, postSaveAstronautDetails.AstronautDuty.DutyTitle);
    }

    [Fact]
    public async Task CreateAstronautDutyHandler_Handle_WhenGivenValidData_ShouldReturnCreateAstronautDutyResult()
    {
        // Arrange 
        var currentDutyCount = DbContext.AstronautDuties.Count();
        var newRank = "A new rank";
        var newTitle = "A new title";

        var existingDuty = DbContext.AstronautDuties
            .AsNoTracking()
            .Where(x => x.DutyEndDate == null)
            .Include(x => x.Person)
            .FirstOrDefault();

        _requestMock.Setup(x => x.PersonName).Returns(existingDuty.Person.Name);
        _requestMock.Setup(x => x.PersonId).Returns(existingDuty.PersonId);
        _requestMock.Setup(x => x.Rank).Returns(newRank);
        _requestMock.Setup(x => x.DutyTitle).Returns(newTitle);
        _requestMock.Setup(x => x.DutyStartDate).Returns(DateTime.Now);

        // Act
        var result = await _sut.Handle(_requestMock.Object, CancellationToken);

        // Assert
        Assert.Equal(currentDutyCount + 1, DbContext.AstronautDuties.Count());
        Assert.IsType<CreateAstronautDutyResult>(result);
        Assert.NotEqual(default(int), result.Id);
        Assert.True(result.Success);
        Assert.Equal((int)HttpStatusCode.OK, result.ResponseCode);
    }

    [Fact]
    public async Task CreateAstronautDutyHandler_WhenGivenNonexistenPersonName_ShouldReturnFalseyResult()
    {
        // Arrange
        _requestMock.Setup(x => x.PersonName).Returns("Another MadUpNameThatBogusWillNotCreate");

        // Act
        var result = await _sut.Handle(_requestMock.Object, CancellationToken);

        // Assert
        Assert.False(result.Success);
        Assert.Equal((int)HttpStatusCode.BadRequest, result.ResponseCode);
    }

    [Fact]
    public async Task CreateAstronautDutyHandler_WhenGivenPreexistingAstronautDutyInfo_ShouldReturnFalseyResult()
    {
        // Arrange
        var existingDuty = DbContext.AstronautDuties.AsNoTracking()
            .Include(x => x.Person)
            .FirstOrDefault();

        _requestMock.Setup(x => x.PersonName).Returns(existingDuty.Person.Name);
        _requestMock.Setup(x => x.Rank).Returns(existingDuty.Rank);
        _requestMock.Setup(x => x.DutyTitle).Returns(existingDuty.DutyTitle);
        _requestMock.Setup(x => x.DutyStartDate).Returns(existingDuty.DutyStartDate);

        // Act
        var result = await _sut.Handle(_requestMock.Object, CancellationToken);

        // Assert
        Assert.False(result.Success);
        Assert.Equal((int)HttpStatusCode.BadRequest, result.ResponseCode);
    }
}
