using NPPAccessControl.Models;
using NPPAccessControl.DataAccess.EF;
using NPPAccessControl.DataAccess.Repositories.Interfaces;

namespace NPPAccessControl.DataAccess.Repositories.Impl;

public class AccessZoneRepository : BaseRepository<AccessZone>, IAccessZoneRepository
{
    private readonly NPPAccessControlContext _context;

    internal AccessZoneRepository(NPPAccessControlContext context)
        : base(context)
    {
        _context = context;
    }

    public IEnumerable<AccessZone> GetByIds(IEnumerable<int> zoneIds)
    {
        var ids = zoneIds.ToList();

        return _context.AccessZones
            .Where(x => ids.Contains(x.ZoneId))
            .ToList();
    }
}