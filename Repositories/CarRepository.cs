using CarDealershipApi.DTOs;
using CarDealershipApi.Models;
using Microsoft.Data.Sqlite;

namespace CarDealershipApi.Repositories;

public class CarRepository : ICarRepository
{
    private readonly string _connectionString;

    public CarRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=data/car_dealership.db";
    }

    public IEnumerable<Car> GetAll()
    {
        var cars = new List<Car>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, firm, model, year, power, color, price, dealer_id
            FROM cars";

        using var reader = command.ExecuteReader();
        while (reader.Read()) cars.Add(MapCar(reader));
        return cars;
    }

    public Car? GetById(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, firm, model, year, power, color, price, dealer_id
            FROM cars WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapCar(reader) : null;
    }

    public Car Create(CarInput input)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO cars (firm, model, year, power, color, price, dealer_id)
            VALUES (@firm, @model, @year, @power, @color, @price, @dealer_id);
            SELECT last_insert_rowid();";
        BindCar(command, input);

        var newId = Convert.ToInt32(command.ExecuteScalar());
        return GetById(newId)!;
    }

    public Car? Update(int id, CarInput input)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE cars
            SET firm = @firm, model = @model, year = @year,
                power = @power, color = @color, price = @price,
                dealer_id = @dealer_id
            WHERE id = @id";
        BindCar(command, input);
        command.Parameters.AddWithValue("@id", id);

        var affected = command.ExecuteNonQuery();
        return affected == 0 ? null : GetById(id);
    }

    public bool Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM cars WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public bool DealerExists(int dealerId)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT 1 FROM dealers WHERE id = @id LIMIT 1";
        command.Parameters.AddWithValue("@id", dealerId);

        return command.ExecuteScalar() != null;
    }

    private static void BindCar(SqliteCommand cmd, CarInput input)
    {
        cmd.Parameters.AddWithValue("@firm", input.Firm);
        cmd.Parameters.AddWithValue("@model", input.Model);
        cmd.Parameters.AddWithValue("@year", input.Year);
        cmd.Parameters.AddWithValue("@power", input.Power);
        cmd.Parameters.AddWithValue("@color", input.Color);
        cmd.Parameters.AddWithValue("@price", input.Price);
        cmd.Parameters.AddWithValue("@dealer_id", (object?)input.DealerId ?? DBNull.Value);
    }

    private static Car MapCar(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Firm = reader.GetString(1),
        Model = reader.GetString(2),
        Year = reader.GetInt32(3),
        Power = reader.GetInt32(4),
        Color = reader.GetString(5),
        Price = reader.GetInt32(6),
        DealerId = reader.IsDBNull(7) ? null : reader.GetInt32(7)
    };
}
