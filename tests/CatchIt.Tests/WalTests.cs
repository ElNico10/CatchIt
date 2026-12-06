namespace CatchIt.Tests;

/// <summary>The database runs in WAL mode so searches are not blocked while prices are being written.</summary>
public class WalTests : TempDatabaseTests
{
    /// <summary>Initialize switches the file to write-ahead logging.</summary>
    [Fact]
    public void Database_UsesWriteAheadLogging()
    {
        using var conn = Db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA journal_mode";
        Assert.Equal("wal", cmd.ExecuteScalar());
    }

    /// <summary>A reader still sees the old data, without waiting or failing, while another connection has an open write.</summary>
    [Fact]
    public void Reader_IsNotBlocked_WhileAnotherConnectionWrites()
    {
        Sql("INSERT INTO Marketplaces (Name) VALUES ('Before')");

        using var writer = Db.Open();
        using var tx = writer.BeginTransaction();
        using (var w = writer.CreateCommand())
        {
            w.Transaction = tx;
            w.CommandText = "INSERT INTO Marketplaces (Name) VALUES ('During')";
            w.ExecuteNonQuery();
        }

        using var reader = Db.Open();
        using var r = reader.CreateCommand();
        r.CommandText = "SELECT COUNT(*) FROM Marketplaces";
        Assert.Equal(1L, r.ExecuteScalar());

        tx.Commit();
        Assert.Equal(2L, r.ExecuteScalar());
    }
}
