using Customer_Portal_API.Model.Response;
using Customer_Portal_API.sqlHelper;
using CustomerPortal.Interface;
using CustomerPortal.Models.Request;
using CustomerPortal.Models.Response.cs;
using Microsoft.Data.SqlClient;

namespace CustomerPortal.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public CustomerService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        private static string GetString(SqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? null : reader.GetString(reader.GetOrdinal(column));
        }

        private static int? GetIntNullable(SqlDataReader reader, string column)
        {
            return reader.IsDBNull(reader.GetOrdinal(column)) ? null : reader.GetInt32(reader.GetOrdinal(column));
        }

        public CustomerResponse GetCustomer(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Customer ID must be positive.", nameof(customerId));

            CustomerResponse customer = null;

            using var conn = _connectionFactory.GetSqlConnection();
            conn.Open();

            const string query = @"
                                    SELECT 
                                        c.FullName,
                                        c.Email,
                                        c.Phone,
                                        a.AddressId,
                                        a.AddressLine1,
                                        a.AddressLine2,
                                        a.AddressLine3,
                                        e.name AS EmiratesName,
                                        co.name AS CountryName
                                    FROM Customers c
                                    LEFT JOIN CustomerAddress ca ON c.CustomerId = ca.CustomerId
                                    LEFT JOIN Address a ON ca.AddressId = a.AddressId
                                    LEFT JOIN Emirates e ON a.EmiratesId = e.EmiratesId
                                    LEFT JOIN Country co ON e.CountryId = co.CountryId
                                    WHERE c.CustomerId = @CustomerId
                                      AND c.IsActive = 1
                                      AND ca.IsActive = 1 ";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (customer == null)
                {
                    customer = new CustomerResponse
                    {
                        CustomerId = customerId,
                        Name = GetString(reader, "FullName"),
                        Email = GetString(reader, "Email"),
                        Phone = GetString(reader, "Phone"),
                        Address = new List<AddressResponse>()
                    };
                }

                // Only add address if it exists
                if (!reader.IsDBNull(reader.GetOrdinal("AddressId")))
                {
                    customer.Address.Add(new AddressResponse
                    {
                        AddressId = reader.GetInt32(reader.GetOrdinal("AddressId")),
                        FlatNo = GetString(reader, "AddressLine1"),
                        Street = GetString(reader, "AddressLine2"),
                        Area = GetString(reader, "AddressLine3"),
                        Emirates = GetString(reader, "EmiratesName"),
                        Country = GetString(reader, "CountryName")
                    });
                }
            }

            return customer;
        }

        public List<CategoryResponse> GetCategory()
        {
            var response = new List<CategoryResponse>();

            using var conn = _connectionFactory.GetSqlConnection();
            conn.Open();

            string query = @"
                            SELECT 
                                CategoryId,
                                RestaurantId,
                                CategoryName,
                                ImagePath,
                                ImageFileName,
                                ImageContentType
                            FROM TBL_MenuCategories
                            WHERE IsActive = 1
                            ORDER BY CategoryName";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            //string baseUrl = "https://yourdomain.com";           
            //string baseUrl = "http://localhost:5000";

            while (reader.Read())
            {
                string imagePath = reader["ImagePath"] as string;

                var category = new CategoryResponse
                {
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    RestaurantId = reader.GetInt32(reader.GetOrdinal("RestaurantId")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                    ImageUrl = imagePath,
                    ImageFileName = reader["ImageFileName"] as string,
                    ImageContentType = reader["ImageContentType"] as string
                };

                response.Add(category);
            }

            return response;
        }

        public List<AddressResponse> GetAddressesByCustomerId(int customerId)
        {
            var addresses = new List<AddressResponse>();

            using var conn = _connectionFactory.GetSqlConnection();
            conn.Open();

            const string query = @"
                                    SELECT 
                                        a.AddressId,
                                        a.AddressLine1 AS FlatNo,
                                        a.AddressLine2 AS Street,
                                        a.AddressLine3 AS Area,
                                        e.name AS EmiratesName,
                                        co.name AS CountryName
                                    FROM CustomerAddress ca
                                    INNER JOIN Address a ON ca.AddressId = a.AddressId
                                    LEFT JOIN Emirates e ON a.EmiratesId = e.EmiratesId
                                    LEFT JOIN Country co ON e.CountryId = co.CountryId
                                    WHERE ca.CustomerId = @CustomerId 
                                      AND ca.IsActive = 1";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                addresses.Add(new AddressResponse
                {
                    AddressId = reader.GetInt32(reader.GetOrdinal("AddressId")),
                    FlatNo = GetString(reader, "FlatNo"),
                    Street = GetString(reader, "Street"),
                    Area = GetString(reader, "Area"),
                    Emirates = GetString(reader, "EmiratesName"),
                    Country = GetString(reader, "CountryName")
                });
            }

            return addresses;
        }

        public int AddCustomerAddress(int customerId, AddressRequest addressRequest)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.", nameof(customerId));

            if (addressRequest == null)
                throw new ArgumentNullException(nameof(addressRequest));

            // Basic validation (you can make it more strict)
            if (addressRequest.EmiratesId <= 0 || addressRequest.CountryId <= 0)
                throw new ArgumentException("Emirates and Country are required.");

            int newAddressId = 0;

            using var conn = _connectionFactory.GetSqlConnection();
            conn.Open();

            using var transaction = conn.BeginTransaction();
            try
            {
                // 1. Insert Address
                const string insertAddress = @"
                                                INSERT INTO Address 
                                                    (AddressLine1, AddressLine2, AddressLine3, EmiratesId, CountryId)
                                                VALUES 
                                                    (@AddressLine1, @AddressLine2, @AddressLine3, @EmiratesId, @CountryId);
                                                SELECT SCOPE_IDENTITY();";

                using (var cmd = new SqlCommand(insertAddress, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@AddressLine1", addressRequest.FlatNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@AddressLine2", addressRequest.Street ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@AddressLine3", addressRequest.Area ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@EmiratesId", addressRequest.EmiratesId);
                    cmd.Parameters.AddWithValue("@CountryId", addressRequest.CountryId);

                    var result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new Exception("Failed to insert address - no ID returned.");

                    newAddressId = Convert.ToInt32(result);
                }

                // 2. Link to Customer
                const string insertLink = @"
                                            INSERT INTO CustomerAddress 
                                                (AddressId, CustomerId, CreatedDate, IsActive)
                                            VALUES 
                                                (@AddressId, @CustomerId, GETDATE(), 1);";

                using (var cmd = new SqlCommand(insertLink, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@AddressId", newAddressId);
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return newAddressId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<CountryResponse> GetLocations()
        {
            var locations = new List<CountryResponse>();

            using var conn = _connectionFactory.GetSqlConnection();
            conn.Open();

            const string query = @"
                                SELECT 
                                    c.CountryId, 
                                    c.name AS CountryName,
                                    e.EmiratesId, 
                                    e.name AS EmiratesName
                                FROM Country c
                                LEFT JOIN Emirates e ON e.CountryId = c.CountryId
                                ORDER BY c.CountryId, e.EmiratesId";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            CountryResponse currentCountry = null;

            while (reader.Read())
            {
                int countryId = reader.GetInt32(reader.GetOrdinal("CountryId"));
                string countryName = reader.GetString(reader.GetOrdinal("CountryName"));

                if (currentCountry == null || currentCountry.CountryId != countryId)
                {
                    currentCountry = new CountryResponse
                    {
                        CountryId = countryId,
                        Name = countryName,
                        Emirates = new List<EmirateResponse>()
                    };
                    locations.Add(currentCountry);
                }

                if (!reader.IsDBNull(reader.GetOrdinal("EmiratesId")))
                {
                    currentCountry.Emirates.Add(new EmirateResponse
                    {
                        EmiratesId = reader.GetInt32(reader.GetOrdinal("EmiratesId")),
                        Name = reader.GetString(reader.GetOrdinal("EmiratesName"))
                    });
                }
            }

            return locations;
        }

        public int UpdateAddressByDeactivatingOld(int customerId, int oldAddressId, AddressRequest addressRequest)
        {
            using var conn = _connectionFactory.GetSqlConnection();
            conn.Open();

            using var transaction = conn.BeginTransaction();
            try
            {
                // 1. Deactivate the OLD link in CustomerAddress
                const string deactivateOld = @"
                                                UPDATE CustomerAddress 
                                                SET IsActive = 0 
                                                WHERE CustomerId = @CustomerId AND AddressId = @AddressId";

                using (var cmd = new SqlCommand(deactivateOld, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    cmd.Parameters.AddWithValue("@AddressId", oldAddressId);
                    cmd.ExecuteNonQuery();
                }

                // 2. Insert the NEW address record
                const string insertNewAddress = @"
                                                INSERT INTO Address (AddressLine1, AddressLine2, AddressLine3, EmiratesId, CountryId)
                                                VALUES (@AddressLine1, @AddressLine2, @AddressLine3, @EmiratesId, @CountryId);
                                                SELECT SCOPE_IDENTITY();";

                int newAddressId = 0;
                using (var cmd = new SqlCommand(insertNewAddress, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@AddressLine1", addressRequest.FlatNo);
                    cmd.Parameters.AddWithValue("@AddressLine2", addressRequest.Street);
                    cmd.Parameters.AddWithValue("@AddressLine3", addressRequest.Area);
                    cmd.Parameters.AddWithValue("@EmiratesId", addressRequest.EmiratesId);
                    cmd.Parameters.AddWithValue("@CountryId", addressRequest.CountryId);
                    newAddressId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 3. Create the NEW link in CustomerAddress as Active
                const string createNewLink = @"
                                                INSERT INTO CustomerAddress (AddressId, CustomerId, CreatedDate, IsActive)
                                                VALUES (@AddressId, @CustomerId, GETDATE(), 1);";

                using (var cmd = new SqlCommand(createNewLink, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@AddressId", newAddressId);
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return newAddressId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}