using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;

namespace MyApp.Tests.Helpers;

public static class TestDbContextFactory
{
    /// <summary>
    /// Cria um AppDbContext com SQLite in-memory isolado por teste.
    /// Ao descartar o contexto, a conexão é fechada e o banco é destruído.
    /// </summary>
    public static AppDbContext Create()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }
}
