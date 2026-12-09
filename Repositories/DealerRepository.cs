using CarDealershipApi.DTOs;
using CarDealershipApi.Models;
using Microsoft.Data.Sqlite;

namespace CarDealershipApi.Repositories;

public class DealerRepository : IDealerRepository
{
    private readonly string _connectionString;

    public DealerRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=data/car_dealership.db";
    }

    public IEnumerable<Dealer> GetAll()
    {
        var dealers = new List<Dealer>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, name, city, address, area, rating
            FROM dealers";

        using var reader = command.ExecuteReader();
        while (reader.Read()) dealers.Add(MapDealer(reader));
        return dealers;
    }

    public Dealer? GetById(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, name, city, address, area, rating
            FROM dealers WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapDealer(reader) : null;
    }

    public Dealer Create(DealerInput input)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO dealers (name, city, address, area, rating)
            VALUES (@name, @city, @address, @area, @rating);
            SELECT last_insert_rowid();";
        BindDealer(command, input);

        var newId = Convert.ToInt32(command.ExecuteScalar());
        return GetById(newId)!;
    }

    public Dealer? Update(int id, DealerInput input)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE dealers
            SET name = @name, city = @city, address = @address,
                area = @area, rating = @rating
            WHERE id = @id";
        BindDealer(command, input);
        command.Parameters.AddWithValue("@id", id);

        var affected = command.ExecuteNonQuery();
        return affected == 0 ? null : GetById(id);
    }

    public bool Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM dealers WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public bool HasCars(int dealerId)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT 1 FROM cars WHERE dealer_id = @id LIMIT 1";
        command.Parameters.AddWithValue("@id", dealerId);

        return command.ExecuteScalar() != null;
    }

    private static void BindDealer(SqliteCommand cmd, DealerInput input)
    {
        cmd.Parameters.AddWithValue("@name", input.Name);
        cmd.Parameters.AddWithValue("@city", input.City);
        cmd.Parameters.AddWithValue("@address", input.Address);
        cmd.Parameters.AddWithValue("@area", (object?)input.Area ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@rating", (object?)input.Rating ?? DBNull.Value);
    }

    private static Dealer MapDealer(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        City = reader.GetString(2),
        Address = reader.GetString(3),
        Area = reader.IsDBNull(4) ? null : reader.GetString(4),
        Rating = reader.IsDBNull(5) ? null : reader.GetDouble(5)
    };
}
