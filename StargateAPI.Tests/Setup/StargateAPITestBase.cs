using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StargateAPI.Business.Data;

namespace StargateAPI.Tests.Setup;

public class StargateAPITestBase
{
    private readonly SqliteConnection _connection;
    private readonly SeedData _seedData;

    public StargateContext DbContext { get; private set; }
    public CancellationToken CancellationToken { get; private set; }

    public StargateAPITestBase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<StargateContext>()
            .UseSqlite(_connection)
            .Options;

        DbContext = new StargateContext(options);
        CancellationToken = new CancellationToken();

        _seedData = new SeedData();
    }

    public void SetUpInMemoryDatabase()
    {
        DbContext.Database.EnsureDeleted();
        DbContext.Database.EnsureCreated();

        _seedData.PersonList = _seedData.GeneratePersonList(100);
        _seedData.AstronautDutyList = _seedData.GenerateAstronautDutyList(20);

        var personList = _seedData.PersonList;
        var astronautDutyList = _seedData.AstronautDutyList;
        var astronautDetailList = _seedData.GenerateAstronautDetailList(20);

        DbContext.People.AddRange(personList);
        DbContext.AstronautDuties.AddRange(astronautDutyList);
        DbContext.AstronautDetails.AddRange(astronautDetailList);

        DbContext.SaveChanges();
        DbContext.ChangeTracker.Clear();
    }

    public void TearDownInMemoryDatabase() => DbContext.Database.EnsureDeleted();
}
