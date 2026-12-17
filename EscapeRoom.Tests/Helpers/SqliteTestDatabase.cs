using EscapeRoom.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EscapeRoom.Tests.Helpers
{
    public sealed class SqliteTestDatabase : IDisposable
    {
        private readonly SqliteConnection connection;

        public SqliteTestDatabase()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using ApplicationDbContext db = CreateContext();
            db.Database.EnsureCreated();
        }

        public ApplicationDbContext CreateContext()
        {
            DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            return new ApplicationDbContext(options);
        }

        public void Dispose()
        {
            connection.Dispose();
        }
    }
}
