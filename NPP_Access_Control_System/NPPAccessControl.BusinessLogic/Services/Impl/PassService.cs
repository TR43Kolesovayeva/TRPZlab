using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using NPPAccessControl.BusinessLogic.DTO;
using NPPAccessControl.BusinessLogic.Services.Interfaces;
using NPPAccessControl.CCL.Security;
using NPPAccessControl.DataAccess.UnitOfWork;
using NPPAccessControl.Models;

namespace NPPAccessControl.BusinessLogic.Services.Impl;

public class PassService : IPassService
{
    private readonly IUnitOfWork _database;
    private readonly IMapper _mapper;

    public PassService(IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _database = unitOfWork;

        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Pass, PassDTO>()
                .ForMember(
                    destination => destination.ZoneIds,
                    options => options.MapFrom(
                        source => source.PassAccessZones
                            .Select(zone => zone.ZoneId)));
        }, NullLoggerFactory.Instance);

        _mapper = configuration.CreateMapper();
    }

    public PassDTO CreatePass(CreatePassDTO request)
    {
        if (!SecurityContext.IsInRole(UserRoles.PassOfficeEmployee))
        {
            throw new MethodAccessException();
        }

        ArgumentNullException.ThrowIfNull(request);

        var person = _database.Persons.Get(request.PersonId);

        if (person == null)
        {
            throw new InvalidOperationException(
                "Person not found.");
        }

        if (request.ValidFrom >= request.ValidUntil)
        {
            throw new ArgumentException(
                "Invalid pass validity period.");
        }

        if (request.ZoneIds == null || request.ZoneIds.Count == 0)
        {
            throw new ArgumentException(
                "At least one access zone is required.");
        }

        var zoneIds = request.ZoneIds.Distinct().ToList();

        var zones = _database.AccessZones
            .GetByIds(zoneIds)
            .ToList();

        if (zones.Count != zoneIds.Count)
        {
            throw new InvalidOperationException(
                "One or more access zones were not found.");
        }

        var pass = new Pass
        {
            PersonId = person.PersonId,
            ValidFrom = request.ValidFrom,
            ValidUntil = request.ValidUntil,
            Status = "Active",
            PassAccessZones = zones
                .Select(zone => new PassAccessZone
                {
                    ZoneId = zone.ZoneId
                })
                .ToList()
        };

        _database.Passes.Create(pass);
        _database.Save();

        return _mapper.Map<PassDTO>(pass);
    }
}