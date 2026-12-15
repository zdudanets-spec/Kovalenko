using Microsoft.Data.Sqlite;

namespace лаба1;

public class RaceRepository
{
    private readonly string connectionString;

    public RaceRepository(string dbPath)
    {
        connectionString = new SqliteConnectionStringBuilder { DataSource = dbPath }.ToString();
    }

    public void Initialize() // создается таблица
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS RaceResults (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Driver TEXT NOT NULL,
                Car TEXT NOT NULL,
                Track TEXT NOT NULL,
                LapSeconds INTEGER NOT NULL
            );";
        cmd.ExecuteNonQuery();
    }

    public List<RaceResult> GetAll() // достаются все записи из базы
    {
        var list = new List<RaceResult>();
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Driver, Car, Track, LapSeconds FROM RaceResults ORDER BY Id;";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new RaceResult
            {
                Id = reader.GetInt64(0),
                Driver = reader.GetString(1),
                Car = reader.GetString(2),
                Track = reader.GetString(3),
                LapSeconds = reader.GetInt32(4)
            });
        }
        return list;
    }

    public long Add(RaceResult row) // добавляется запись
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO RaceResults (Driver, Car, Track, LapSeconds)
            VALUES ($d, $c, $t, $s);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$d", row.Driver);
        cmd.Parameters.AddWithValue("$c", row.Car);
        cmd.Parameters.AddWithValue("$t", row.Track);
        cmd.Parameters.AddWithValue("$s", row.LapSeconds);
        return (long)cmd.ExecuteScalar()!;
    }

    public void Update(RaceResult row) // меняется запись
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            UPDATE RaceResults SET Driver = $d, Car = $c, Track = $t, LapSeconds = $s
            WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$d", row.Driver);
        cmd.Parameters.AddWithValue("$c", row.Car);
        cmd.Parameters.AddWithValue("$t", row.Track);
        cmd.Parameters.AddWithValue("$s", row.LapSeconds);
        cmd.Parameters.AddWithValue("$id", row.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(long id) // удаляется запись
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM RaceResults WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public void ReplaceAll(List<RaceResult> rows) // очищение таблицы
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            using (var del = connection.CreateCommand())
            {
                del.Transaction = transaction;
                del.CommandText = "DELETE FROM RaceResults;";
                del.ExecuteNonQuery();
            }
            using (var seq = connection.CreateCommand())
            {
                seq.Transaction = transaction;
                seq.CommandText = "DELETE FROM sqlite_sequence WHERE name = 'RaceResults';";
                seq.ExecuteNonQuery();
            }
            foreach (var row in rows)
            {
                using var ins = connection.CreateCommand();
                ins.Transaction = transaction;
                ins.CommandText = @"
                    INSERT INTO RaceResults (Id, Driver, Car, Track, LapSeconds)
                    VALUES ($id, $d, $c, $t, $s);";
                ins.Parameters.AddWithValue("$id", row.Id);
                ins.Parameters.AddWithValue("$d", row.Driver);
                ins.Parameters.AddWithValue("$c", row.Car);
                ins.Parameters.AddWithValue("$t", row.Track);
                ins.Parameters.AddWithValue("$s", row.LapSeconds);
                ins.ExecuteNonQuery();
            }
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}