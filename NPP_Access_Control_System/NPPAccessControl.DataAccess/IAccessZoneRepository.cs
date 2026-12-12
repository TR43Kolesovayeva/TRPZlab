using NPPAccessControl.Models;

namespace NPPAccessControl.DataAccess.Repositories.Interfaces;

public interface IAccessZoneRepository : IRepository<AccessZone>
{
    IEnumerable<AccessZone> GetByIds(IEnumerable<int> zoneIds);
}