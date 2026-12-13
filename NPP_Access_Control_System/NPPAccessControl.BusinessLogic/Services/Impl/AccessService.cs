using NPPAccessControl.BusinessLogic.DTO;
using NPPAccessControl.BusinessLogic.Services.Interfaces;
using NPPAccessControl.CCL.Security;
using NPPAccessControl.DataAccess.UnitOfWork;
using NPPAccessControl.Models;

namespace NPPAccessControl.BusinessLogic.Services.Impl;

public class AccessService : IAccessService
{
    private readonly IUnitOfWork _database;

    public AccessService(IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);
        _database = unitOfWork;
    }

    public AccessCheckDTO CheckAccess(int passId, int zoneId)
    {
        if (!SecurityContext.IsInRole(UserRoles.CheckpointOperator))
        {
            throw new MethodAccessException();
        }

        var currentUser = SecurityContext.CurrentUser!;
        var user = _database.Users.Get(currentUser.UserId);

        if (user == null || user.Role != UserRoles.CheckpointOperator)
        {
            throw new MethodAccessException();
        }

        var now = DateTime.Now;

        var result = new AccessCheckDTO
        {
            PassId = passId,
            ZoneId = zoneId,
            EventTime = now
        };

        var pass = _database.Passes.GetWithAccessZones(passId);
        var zone = _database.AccessZones.Get(zoneId);

        if (pass == null)
        {
            result.Message = "Pass not found.";
            return result;
        }

        if (zone == null)
        {
            result.Message = "Access zone not found.";
            return result;
        }

        if (pass.Status != "Active")
        {
            result.Message = "Pass is not active.";
        }
        else if (now < pass.ValidFrom || now > pass.ValidUntil)
        {
            result.Message = "Pass is outside its validity period.";
        }
        else if (!pass.PassAccessZones.Any(x => x.ZoneId == zoneId))
        {
            result.Message = "Access to this zone is denied.";
        }
        else
        {
            result.IsAllowed = true;
            result.Message = "Access granted.";
        }

        var record = new AccessRecord
        {
            PassId = passId,
            ZoneId = zoneId,
            UserId = currentUser.UserId,
            EventTime = now,
            EventType = result.IsAllowed
                ? "AccessGranted"
                : "AccessDenied"
        };

        _database.AccessRecords.Create(record);
        _database.Save();

        return result;
    }
}
