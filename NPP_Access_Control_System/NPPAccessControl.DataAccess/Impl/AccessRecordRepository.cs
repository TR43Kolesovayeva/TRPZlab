using NPPAccessControl.Models;
using NPPAccessControl.DataAccess.EF;
using NPPAccessControl.DataAccess.Repositories.Interfaces;

namespace NPPAccessControl.DataAccess.Repositories.Impl;

public class AccessRecordRepository : BaseRepository<AccessRecord>, IAccessRecordRepository
{
    internal AccessRecordRepository(NPPAccessControlContext context)
        : base(context)
    {
    }
}