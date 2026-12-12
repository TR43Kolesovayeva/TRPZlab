using NPPAccessControl.Models;

namespace NPPAccessControl.DataAccess.Repositories.Interfaces;

public interface IPassRepository : IRepository<Pass>
{
    IEnumerable<Pass> GetByPersonId(int personId);
    Pass? GetWithAccessZones(int passId);
}