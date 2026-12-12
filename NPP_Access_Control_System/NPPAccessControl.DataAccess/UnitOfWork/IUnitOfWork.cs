using NPPAccessControl.DataAccess.Repositories.Interfaces;

namespace NPPAccessControl.DataAccess.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IPersonRepository Persons { get; }
    IPassRepository Passes { get; }
    IAccessZoneRepository AccessZones { get; }
    IAccessRecordRepository AccessRecords { get; }
    IUserRepository Users { get; }

    void Save();
}