using McpLayerServer.Application;
using Microsoft.Data.Sqlite;
namespace McpLayerServer.Infrastructure;

public class ProductRepository : IGetRepository<ProductDTO>, ISaveRepository<ProductDTO>
{
    private readonly string _connectionString;

    public ProductRepository()
    {
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(AppContext.BaseDirectory, "data.db")
        }.ToString();

        CreateTable();
    }

    public List<ProductDTO> Get()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Price FROM Products";

        using var reader = command.ExecuteReader();
        var products = new List<ProductDTO>();
        while (reader.Read())
        {
            products.Add(new ProductDTO
            {
                Id = reader.GetGuid(0),
                Name = reader.GetString(1),
                Price = reader.GetDecimal(2)
            });
        }

        return products;
    }

    public async Task Save(ProductDTO entity)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Products (Id, Name, Price) VALUES ($id, $name, $price)";
        command.Parameters.AddWithValue("$id", entity.Id);
        command.Parameters.AddWithValue("$name", entity.Name);
        command.Parameters.AddWithValue("$price", entity.Price);

        await command.ExecuteNonQueryAsync();
    }

    private void CreateTable()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        // Price is TEXT because SQLite has no decimal type; REAL would lose precision.
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Products (
                Id TEXT NOT NULL PRIMARY KEY,
                Name TEXT NOT NULL,
                Price TEXT NOT NULL
            )
            """;
        command.ExecuteNonQuery();
    }
}
