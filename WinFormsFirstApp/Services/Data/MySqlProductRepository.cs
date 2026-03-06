using MySqlConnector;
using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services.Data
{
    public sealed class MySqlProductRepository : IProductRepository
    {
        private readonly string _connectionString;
        private readonly ILogger _logger;

        public MySqlProductRepository(ILogger logger)
        {
            _connectionString = Config.ConnectionString;
            _logger = logger;
            EnsureTableExists();
        }

        private void EnsureTableExists()
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            CREATE TABLE IF NOT EXISTS Products (
                                Id CHAR(36) PRIMARY KEY,
                                Name VARCHAR(255) NOT NULL,
                                Type VARCHAR(100) NOT NULL,
                                Quantity INT NOT NULL
                            )";
                        cmd.ExecuteNonQuery();
                    }
                    _logger.LogInfo("Products table ensured in MySQL");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to ensure Products table", ex);
                throw;
            }
        }

        public void Load()
        {
            // For MySQL, Load is not typically needed; data is queried on demand.
            _logger.LogInfo("MySQL ProductRepository loaded");
        }

        public void Add(Product item)
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            INSERT INTO Products (Id, Name, Type, Quantity)
                            VALUES (@id, @name, @type, @quantity)";
                        cmd.Parameters.AddWithValue("@id", item.Id.ToString());
                        cmd.Parameters.AddWithValue("@name", item.Name);
                        cmd.Parameters.AddWithValue("@type", item.Type);
                        cmd.Parameters.AddWithValue("@quantity", item.Quantity);
                        cmd.ExecuteNonQuery();
                    }
                    _logger.LogInfo($"Added Product {item.Id} to MySQL");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to add Product {item.Id}", ex);
                throw;
            }
        }

        public void Update(Product item)
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            UPDATE Products 
                            SET Name = @name, Type = @type, Quantity = @quantity
                            WHERE Id = @id";
                        cmd.Parameters.AddWithValue("@id", item.Id.ToString());
                        cmd.Parameters.AddWithValue("@name", item.Name);
                        cmd.Parameters.AddWithValue("@type", item.Type);
                        cmd.Parameters.AddWithValue("@quantity", item.Quantity);
                        cmd.ExecuteNonQuery();
                    }
                    _logger.LogInfo($"Updated Product {item.Id} in MySQL");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to update Product {item.Id}", ex);
                throw;
            }
        }

        public void Delete(Product item)
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM Products WHERE Id = @id";
                        cmd.Parameters.AddWithValue("@id", item.Id.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    _logger.LogInfo($"Deleted Product {item.Id} from MySQL");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to delete Product {item.Id}", ex);
                throw;
            }
        }

        public IEnumerable<Product> GetFiltered(string search, string type, int sortIndex)
        {
            try
            {
                var query = "SELECT * FROM Products WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query += " AND (Name LIKE @search OR Type LIKE @search)";
                }

                if (!string.IsNullOrWhiteSpace(type) && type != "All")
                {
                    query += " AND Type = @type";
                }

                query += sortIndex switch
                {
                    1 => " ORDER BY Name DESC",
                    2 => " ORDER BY Quantity ASC",
                    3 => " ORDER BY Quantity DESC",
                    _ => " ORDER BY Name ASC"
                };

                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = query;
                        if (!string.IsNullOrWhiteSpace(search))
                        {
                            cmd.Parameters.AddWithValue("@search", $"%{search}%");
                        }
                        if (!string.IsNullOrWhiteSpace(type) && type != "All")
                        {
                            cmd.Parameters.AddWithValue("@type", type);
                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            var products = new List<Product>();
                            while (reader.Read())
                            {
                                products.Add(new Product
                                {
                                    Id = Guid.Parse((reader["Id"].ToString() ?? Guid.NewGuid().ToString())),
                                    Name = reader["Name"].ToString() ?? "",
                                    Type = reader["Type"].ToString() ?? "",
                                    Quantity = (int)reader["Quantity"]
                                });
                            }
                            return products;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to get filtered products from MySQL", ex);
                throw;
            }
        }

        public List<string> GetUniqueTypes()
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT DISTINCT Type FROM Products ORDER BY Type ASC";

                        using (var reader = cmd.ExecuteReader())
                        {
                            var types = new List<string>();
                            while (reader.Read())
                            {
                                types.Add(reader["Type"].ToString() ?? "");
                            }
                            return types;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to get unique product types from MySQL", ex);
                throw;
            }
        }
    }
}
