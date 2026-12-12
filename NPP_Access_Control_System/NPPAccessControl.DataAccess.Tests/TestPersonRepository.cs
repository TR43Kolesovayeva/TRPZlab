using Microsoft.EntityFrameworkCore;
using NPPAccessControl.DataAccess.Repositories.Impl;
using NPPAccessControl.Models;

namespace NPPAccessControl.DataAccess.Tests;

public class TestPersonRepository : BaseRepository<Person>
{
    public TestPersonRepository(DbContext context)
        : base(context)
    {
    }
}