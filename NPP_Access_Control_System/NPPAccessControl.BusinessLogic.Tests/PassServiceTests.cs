using Moq;
using Xunit;
using NPPAccessControl.BusinessLogic.DTO;
using NPPAccessControl.BusinessLogic.Services.Impl;
using NPPAccessControl.CCL.Security;
using NPPAccessControl.DataAccess.Repositories.Interfaces;
using NPPAccessControl.DataAccess.UnitOfWork;
using NPPAccessControl.Models;

namespace NPPAccessControl.BusinessLogic.Tests;

public class PassServiceTests : IDisposable
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IPersonRepository> _persons = new();
    private readonly Mock<IPassRepository> _passes = new();
    private readonly Mock<IAccessZoneRepository> _zones = new();

    public PassServiceTests()
    {
        _unitOfWork.Setup(x => x.Persons)
            .Returns(_persons.Object);

        _unitOfWork.Setup(x => x.Passes)
            .Returns(_passes.Object);

        _unitOfWork.Setup(x => x.AccessZones)
            .Returns(_zones.Object);

        SecurityContext.SetCurrentUser(
            new Identity(
                1,
                "TestEmployee",
                UserRoles.PassOfficeEmployee));
    }

    private static CreatePassDTO GetValidRequest()
    {
        return new CreatePassDTO
        {
            PersonId = 1,
            ValidFrom = new DateTime(2026, 12, 13),
            ValidUntil = new DateTime(2026, 12, 20),
            ZoneIds = new List<int> { 1, 2 }
        };
    }

    [Fact]
    public void Ctor_InputNull_ThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new PassService(null!));
    }

    [Fact]
    public void CreatePass_UserIsCheckpointOperator_ThrowMethodAccessException()
    {
        SecurityContext.SetCurrentUser(
            new Identity(
                2,
                "TestOperator",
                UserRoles.CheckpointOperator));

        var service = new PassService(_unitOfWork.Object);

        Assert.Throws<MethodAccessException>(
            () => service.CreatePass(GetValidRequest()));
    }

    [Fact]
    public void CreatePass_PersonNotFound_ThrowInvalidOperationException()
    {
        _persons.Setup(x => x.Get(1))
            .Returns((Person?)null);

        var service = new PassService(_unitOfWork.Object);

        Assert.Throws<InvalidOperationException>(
            () => service.CreatePass(GetValidRequest()));
    }

    [Fact]
    public void CreatePass_InvalidDates_ThrowArgumentException()
    {
        _persons.Setup(x => x.Get(1))
            .Returns(new Person { PersonId = 1 });

        var request = GetValidRequest();
        request.ValidUntil = request.ValidFrom.AddDays(-1);

        var service = new PassService(_unitOfWork.Object);

        Assert.Throws<ArgumentException>(
            () => service.CreatePass(request));
    }

    [Fact]
    public void CreatePass_ZoneNotFound_ThrowInvalidOperationException()
    {
        _persons.Setup(x => x.Get(1))
            .Returns(new Person { PersonId = 1 });

        _zones.Setup(x => x.GetByIds(
                It.IsAny<IEnumerable<int>>()))
            .Returns(new List<AccessZone>
            {
                new AccessZone { ZoneId = 1 }
            });

        var service = new PassService(_unitOfWork.Object);

        Assert.Throws<InvalidOperationException>(
            () => service.CreatePass(GetValidRequest()));
    }

    [Fact]
    public void CreatePass_ValidRequest_SavePassAndReturnCorrectDTO()
    {
        _persons.Setup(x => x.Get(1))
            .Returns(new Person { PersonId = 1 });

        _zones.Setup(x => x.GetByIds(
                It.IsAny<IEnumerable<int>>()))
            .Returns(new List<AccessZone>
            {
                new AccessZone { ZoneId = 1 },
                new AccessZone { ZoneId = 2 }
            });

        _passes.Setup(x => x.Create(It.IsAny<Pass>()))
            .Callback<Pass>(pass => pass.PassId = 10);

        var request = GetValidRequest();
        var service = new PassService(_unitOfWork.Object);

        var result = service.CreatePass(request);

        Assert.Equal(10, result.PassId);
        Assert.Equal(request.PersonId, result.PersonId);
        Assert.Equal(request.ValidFrom, result.ValidFrom);
        Assert.Equal(request.ValidUntil, result.ValidUntil);
        Assert.Equal("Active", result.Status);
        Assert.Equal(request.ZoneIds, result.ZoneIds);

        _passes.Verify(
            x => x.Create(It.IsAny<Pass>()),
            Times.Once());

        _unitOfWork.Verify(
            x => x.Save(),
            Times.Once());
    }

    public void Dispose()
    {
        SecurityContext.Clear();
    }
}