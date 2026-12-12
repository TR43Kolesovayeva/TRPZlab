using NPPAccessControl.Models;
using NPPAccessControl.DataAccess.EF;
using NPPAccessControl.DataAccess.Repositories.Interfaces;

namespace NPPAccessControl.DataAccess.Repositories.Impl;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    internal UserRepository(NPPAccessControlContext context)
        : base(context)
    {
    }
}