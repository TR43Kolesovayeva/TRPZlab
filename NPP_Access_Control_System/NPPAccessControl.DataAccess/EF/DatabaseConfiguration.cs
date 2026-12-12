using Microsoft.EntityFrameworkCore;

namespace NPPAccessControl.DataAccess.EF;

public static class DatabaseConfiguration
{
    public const string ConnectionString =
        @"Server=localhost\SQLEXPRESS;Database=NPPAccessControlDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static DbContextOptions<NPPAccessControlContext> CreateOptions()
    {
        return new DbContextOptionsBuilder<NPPAccessControlContext>()
            .UseSqlServer(ConnectionString)
            .Options;
    }
}