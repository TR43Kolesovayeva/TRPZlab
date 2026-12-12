using NPPAccessControl.Models;
using NPPAccessControl.DataAccess.EF;
using NPPAccessControl.DataAccess.Repositories.Interfaces;

namespace NPPAccessControl.DataAccess.Repositories.Impl;

public class PersonRepository : BaseRepository<Person>, IPersonRepository
{
    internal PersonRepository(NPPAccessControlContext context)
        : base(context)
    {
    }
}