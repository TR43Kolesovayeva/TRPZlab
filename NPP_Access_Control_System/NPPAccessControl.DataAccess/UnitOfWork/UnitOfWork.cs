using NPPAccessControl.DataAccess.EF;
using NPPAccessControl.DataAccess.Repositories.Interfaces;
using NPPAccessControl.DataAccess.Repositories.Impl;

namespace NPPAccessControl.DataAccess.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly NPPAccessControlContext _context;

    public IPersonRepository Persons { get; }
    public IPassRepository Passes { get; }
    public IAccessZoneRepository AccessZones { get; }
    public IAccessRecordRepository AccessRecords { get; }
    public IUserRepository Users { get; }

    public UnitOfWork(NPPAccessControlContext context)
    {
        _context = context;

        Persons = new PersonRepository(_context);
        Passes = new PassRepository(_context);
        AccessZones = new AccessZoneRepository(_context);
        AccessRecords = new AccessRecordRepository(_context);
        Users = new UserRepository(_context);
    }

    public void Save()
    {
        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}