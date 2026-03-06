using MySqlConnector;
using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services.Data
{
    public sealed class MySqlCustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;
        private readonly ILogger _logger;

        public MySqlCustomerRepository(ILogger logger)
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
                            CREATE TABLE IF NOT EXISTS Customers (
                                Id CHAR(36) PRIMARY KEY,
                                Name VARCHAR(255) NOT NULL,
                                Email VARCHAR(255) NOT NULL,
                                Address VARCHAR(500),
                                DialCode VARCHAR(10),
                                PhoneNumber VARCHAR(20)
                            )";
                        cmd.ExecuteNonQuery();
                    }
                    _logger.LogInfo("Customers table ensured in MySQL");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to ensure Customers table", ex);
                throw;
            }
        }

        public void Load()
        {
            // For MySQL, Load is not typically needed; data is queried on demand.
            _logger.LogInfo("MySQL CustomerRepository loaded");
        }

        public void Add(Customer item)
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            INSERT INTO Customers (Id, Name, Email, Address, DialCode, PhoneNumber)
                            VALUES (@id, @name, @email, @address, @dialCode, @phoneNumber)";
                        cmd.Parameters.AddWithValue("@id", item.Id.ToString());
                        cmd.Parameters.AddWithValue("@name", item.Name);
                        cmd.Parameters.AddWithValue("@email", item.Email);
                        cmd.Parameters.AddWithValue("@address", item.Address);
                        cmd.Parameters.AddWithValue("@dialCode", item.DialCode);
                        cmd.Parameters.AddWithValue("@phoneNumber", item.PhoneNumber);
                        cmd.ExecuteNonQuery();
                    }
                    _logger.LogInfo($"Added Customer {item.Id} to MySQL");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to add Customer {item.Id}", ex);
                throw;
            }
        }

        public void Update(Customer item)
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            UPDATE Customers 
                            SET Name = @name, Email = @email, Address = @address, 
                                DialCode = @dialCode, PhoneNumber = @phoneNumber
                            WHERE Id = @id";
                        cmd.Parameters.AddWithValue("@id", item.Id.ToString());
                        cmd.Parameters.AddWithValue("@name", item.Name);
                        cmd.Parameters.AddWithValue("@email", item.Email);
                        cmd.Parameters.AddWithValue("@address", item.Address);
                        cmd.Parameters.AddWithValue("@dialCode", item.DialCode);
                        cmd.Parameters.AddWithValue("@phoneNumber", item.PhoneNumber);
                        cmd.ExecuteNonQuery();
                    }
                    _logger.LogInfo($"Updated Customer {item.Id} in MySQL");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to update Customer {item.Id}", ex);
                throw;
            }
        }

        public void Delete(Customer item)
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM Customers WHERE Id = @id";
                        cmd.Parameters.AddWithValue("@id", item.Id.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    _logger.LogInfo($"Deleted Customer {item.Id} from MySQL");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to delete Customer {item.Id}", ex);
                throw;
            }
        }

        public IEnumerable<Customer> GetFiltered(string search, int sortIndex)
        {
            try
            {
                var query = "SELECT * FROM Customers WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query += @" AND (Name LIKE @search OR Email LIKE @search OR 
                               CONCAT(DialCode, PhoneNumber) LIKE @search)";
                }

                query += sortIndex switch
                {
                    1 => " ORDER BY Name DESC",
                    2 => " ORDER BY Email ASC",
                    3 => " ORDER BY Email DESC",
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

                        using (var reader = cmd.ExecuteReader())
                        {
                            var customers = new List<Customer>();
                            while (reader.Read())
                            {
                                customers.Add(new Customer
                                {
                                    Id = Guid.Parse((reader["Id"].ToString() ?? Guid.NewGuid().ToString())),
                                    Name = reader["Name"].ToString() ?? "",
                                    Email = reader["Email"].ToString() ?? "",
                                    Address = reader["Address"].ToString() ?? "",
                                    DialCode = reader["DialCode"].ToString() ?? "",
                                    PhoneNumber = reader["PhoneNumber"].ToString() ?? ""
                                });
                            }
                            return customers;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to get filtered customers from MySQL", ex);
                throw;
            }
        }
    }
}
