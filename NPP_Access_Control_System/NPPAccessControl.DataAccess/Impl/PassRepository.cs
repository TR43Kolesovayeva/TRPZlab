using Microsoft.EntityFrameworkCore;
using NPPAccessControl.Models;
using NPPAccessControl.DataAccess.EF;
using NPPAccessControl.DataAccess.Repositories.Interfaces;

namespace NPPAccessControl.DataAccess.Repositories.Impl;

public class PassRepository : BaseRepository<Pass>, IPassRepository
{
    private readonly NPPAccessControlContext _context;

    internal PassRepository(NPPAccessControlContext context)
        : base(context)
    {
        _context = context;
    }

    public IEnumerable<Pass> GetByPersonId(int personId)
    {
        return _context.Passes
            .Where(x => x.PersonId == personId)
            .ToList();
    }

    public Pass? GetWithAccessZones(int passId)
    {
        return _context.Passes
            .Include(x => x.Person)
            .Include(x => x.PassAccessZones)
            .ThenInclude(x => x.AccessZone)
            .FirstOrDefault(x => x.PassId == passId);
    }
}