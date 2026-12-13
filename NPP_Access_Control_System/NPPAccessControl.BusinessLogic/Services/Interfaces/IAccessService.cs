using NPPAccessControl.BusinessLogic.DTO;

namespace NPPAccessControl.BusinessLogic.Services.Interfaces;

public interface IAccessService
{
    AccessCheckDTO CheckAccess(int passId, int zoneId);
}
