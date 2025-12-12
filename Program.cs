using System;
using Npgsql;

string? connString = "Host=Localhost;Username=deepankarkarn;Database=postgres";

Console.WriteLine("Connecting to Postgresql database...");

await using var conn = new NpgsqlConnection(connString);
await conn.OpenAsync();

await using (var cmd = new NpgsqlCommand("CREATE TABLE IF NOT EXISTS cars (id SERIAL PRIMARY KEY, name TEXT, price INT)", conn))
{
    await cmd.ExecuteNonQueryAsync();
}

Console.WriteLine("Inserting data into database...");
await using (var cmd = new NpgsqlCommand("INSERT INTO cars (name, price) VALUES (@p1, @p2)", conn))
{
    cmd.Parameters.AddWithValue("p1", "XUV 700");
    cmd.Parameters.AddWithValue("p2", 2200000);
    await cmd.ExecuteNonQueryAsync();
}

Console.WriteLine("Reading data...");
await using (var cmd = new NpgsqlCommand("SELECT id, name, price FROM cars", conn))
await using (var reader = await cmd.ExecuteReaderAsync())
{
    while (await reader.ReadAsync())
    {
        Console.WriteLine($"ID: {reader.GetInt32(0)}, Car: {reader.GetString(1)}, Price: {reader.GetInt32(2)}");
    }
}