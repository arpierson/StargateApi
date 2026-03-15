using Bogus;
using StargateAPI.Business.Data;

namespace StargateAPI.Tests.Setup;

public class SeedData
{
    public List<Business.Data.Person> PersonList { get; set; }
    public List<AstronautDuty> AstronautDutyList { get; set; }

    public List<Business.Data.Person> GeneratePersonList(int numberToGenerate)
    {
        var personFaker = new Faker<Business.Data.Person>()
            .StrictMode(false)
            .RuleFor(e => e.Id, f => ++f.IndexVariable)
            .RuleFor(e => e.Name, f => f.Name.FullName());

        return personFaker.Generate(numberToGenerate);
    }

    public List<AstronautDuty> GenerateAstronautDutyList(int numberToGenerate)
    {
        if (numberToGenerate < PersonList.Count)
            numberToGenerate = PersonList.Count;

        var personStack = new Stack<Business.Data.Person>(PersonList);

        var astronautDutyFaker = new Faker<AstronautDuty>()
            .StrictMode(false)
            .RuleFor(e => e.Id, f => ++f.IndexVariable)
            .RuleFor(e => e.Person, f => f.PickRandom(personStack.Pop()))
            .RuleFor(e => e.PersonId, (f, e) => e.Person.Id)
            .RuleFor(e => e.Rank, f => f.Lorem.Word())
            .RuleFor(e => e.DutyTitle, f => f.Name.JobTitle())
            .RuleFor(e => e.DutyStartDate, DateTime.Now);

        return astronautDutyFaker.Generate(numberToGenerate);
    }

    public List<AstronautDetail> GenerateAstronautDetailList(int numberToGenerate)
    {
        var astronautDutyStack = new Stack<AstronautDuty>(AstronautDutyList);

        var astronautDetailFaker = new Faker<AstronautDetail>()
            .StrictMode(false)
            .RuleFor(e => e.Id, f => ++f.IndexVariable)
            .RuleFor(e => e.AstronautDuty, f => f.PickRandom(astronautDutyStack.Pop()))
            .RuleFor(e => e.Person, (f, e) => e.AstronautDuty.Person)
            .RuleFor(e => e.CurrentDutyId, (f, e) => e.AstronautDuty.Id)
            .RuleFor(e => e.PersonId, (f, e) => e.Person.Id)
            .RuleFor(e => e.CareerStartDate, (f, e) => e.AstronautDuty.DutyStartDate);

        return astronautDetailFaker.Generate(numberToGenerate);
    }
}