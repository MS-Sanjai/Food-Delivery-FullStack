using Customer_Portal_API.sqlHelper;
using CustomerPortal.Interface;
using CustomerPortal.Models.Response.cs;

using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;


namespace CustomerPortal.Service
{
    public class RestaurantService : IRestaurantService
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public RestaurantService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }
        public List<RestaurantResponse> GetRestaurants()
        {
            var result = new Dictionary<int, RestaurantResponse>();

            try
            {
                using var conn = _connectionFactory.GetSqlConnection();
                string query = @"
                SELECT
                    r.RestaurantId,
                    r.RestaurantName,
                    r.Code,
                    r.Mobile,
                    r.Tel,
                    r.WhatsApp,
                    r.Location,
                    r.Street,
                    r.ItemType,
                    r.SpecialOffer,
                    emi.Name AS EmiratesName,
                    con.Name AS CountryName,
                    r.LogoPath,
                    r.CoverPicPath,
                    m.MenuItemId,
                    m.ItemCode,
                    m.ItemName,
                    m.ItemNameArabic,
                    m.Description,
                    m.ItemType,
                    m.ImagePath,                   
                    m.ImageContentType,        
                    m.PriceSmall,
                    m.PriceMedium,
                    m.PriceLarge,
                    m.Status,
                    m.SubCategory
                FROM Restaurant r
                LEFT JOIN Emirates emi ON emi.EmiratesId = r.EmiratesId
                LEFT JOIN Country con ON con.CountryId = r.CountryId
                LEFT JOIN TBL_MenuItems m ON m.RestaurantId = r.RestaurantId AND m.Status = 'Available'
                ORDER BY r.RestaurantId, m.MenuItemId";

                conn.Open();
                using var cmd = new SqlCommand(query, conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int restaurantId = Convert.ToInt32(reader["RestaurantId"]);
                        string restaurantImageUrl = reader["LogoPath"] as string;
                        string coverImageUrl = reader["CoverPicPath"] as string;

                        // Create restaurant entry if not exists
                        if (!result.ContainsKey(restaurantId))
                        {
                            result[restaurantId] = new RestaurantResponse
                            {
                                RestaurantId = restaurantId,
                                RestaurantName = GetString(reader, "RestaurantName"),
                                Code = GetString(reader, "Code"),
                                Mobile = GetString(reader, "Mobile"),
                                Tel = GetString(reader, "Tel"),
                                Whatsapp = GetString(reader, "WhatsApp"),
                                Location = GetString(reader, "Location"),
                                Street = GetString(reader, "Street"),
                                Emirates = GetString(reader, "EmiratesName"),
                                Country = GetString(reader, "CountryName"),
                                ItemType= GetString(reader,"ItemType"),
                                 SpecialOffer= GetString(reader, "SpecialOffer"),
                                MenuItems = new List<MenuItemsResponse>(),
                                RestaurantImageUrl = restaurantImageUrl,
                                CoverImageUrl = coverImageUrl
                            };
                        }

                        // Add Menu Item if exists
                        if (reader["MenuItemId"] != DBNull.Value)
                        {
                            string menuUrl = reader["ImagePath"] as string;
                            var menuItem = new MenuItemsResponse
                            {
                                MenuItemId = Convert.ToInt32(reader["MenuItemId"]),
                                ItemCode = GetString(reader, "ItemCode"),
                                ItemName = GetString(reader, "ItemName"),
                                ItemNameArabic = GetString(reader, "ItemNameArabic"),
                                Description = GetString(reader, "Description"),
                                PriceSmall = GetDecimal(reader, "PriceSmall"),
                                PriceMedium = GetDecimal(reader, "PriceMedium"),
                                PriceLarge = GetDecimal(reader, "PriceLarge"),
                                Status = GetString(reader, "Status"),
                                SubCategory = GetString(reader, "SubCategory"),
                                Image = menuUrl
                            };
                            result[restaurantId].MenuItems.Add(menuItem);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Consider proper logging instead of Console.WriteLine in production
                Console.WriteLine($"Error in GetRestaurants: {ex.Message}");
            }

            return result.Values.ToList();
        }

        private static string GetString(SqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? null : reader[column].ToString();
        }

        private static int GetInt(SqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? 0 : Convert.ToInt32(reader[column]);
        }
        private static decimal GetDecimal(SqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? 0 : Convert.ToDecimal(reader[column]);
        }

        public List<MenuItemsResponse> GetMenuItems(int restaurantId)
        {
            var menuItems = new List<MenuItemsResponse>();

            using var conn = _connectionFactory.GetSqlConnection();
            // Updated query to JOIN with TBL_CategoryDefaultNotes
            string query = @"
        SELECT
            m.MenuItemId,
            m.RestaurantId,
            m.ItemCode,
            m.ItemName,
            m.ItemNameArabic,
            m.Description,
            m.ItemType,
            m.ImagePath,
            m.PriceLarge,
            m.PriceMedium,
            m.PriceSmall,
            m.Quantity,
            m.Status,
            m.SubCategory,
            cat.CategoryName AS MenuCategoryName,
            dn.NoteText  -- Fetch the default note
        FROM TBL_MenuItems m
        LEFT JOIN TBL_MenuCategories cat ON cat.CategoryId = m.MainCategoryId
        LEFT JOIN TBL_CategoryDefaultNotes dn ON dn.CategoryId = m.MainCategoryId
        WHERE m.RestaurantId = @Id AND m.Status = 'Available'
        ORDER BY m.MenuItemId";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = restaurantId;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int itemId = GetInt(reader, "MenuItemId");
                        var existingItem = menuItems.FirstOrDefault(x => x.MenuItemId == itemId);

                        if (existingItem == null)
                        {
                            var item = new MenuItemsResponse
                            {
                                MenuItemId = itemId,
                                RestaurantId = GetInt(reader, "RestaurantId"),
                                ItemCode = GetString(reader, "ItemCode"),
                                ItemName = GetString(reader, "ItemName"),
                                ItemNameArabic = GetString(reader, "ItemNameArabic"),
                                Description = GetString(reader, "Description"),
                                ItemType = GetString(reader, "ItemType"),
                                PriceLarge = GetDecimal(reader, "PriceLarge"),
                                PriceMedium = GetDecimal(reader, "PriceMedium"),
                                PriceSmall = GetDecimal(reader, "PriceSmall"),
                                Quantity = GetInt(reader, "Quantity"),
                                Status = GetString(reader, "Status"),
                                SubCategory = GetString(reader, "SubCategory"),
                                MenuCategory = GetString(reader, "MenuCategoryName"),
                                Image = reader["ImagePath"] as string,
                                DefaultKitchenNotes = new List<string>()
                            };

                            // Add the first note if it exists
                            string note = GetString(reader, "NoteText");
                            if (!string.IsNullOrEmpty(note)) item.DefaultKitchenNotes.Add(note);

                            menuItems.Add(item);
                        }
                        else
                        {
                            // If the item already exists in the list, just add the next note
                            string note = GetString(reader, "NoteText");
                            if (!string.IsNullOrEmpty(note)) existingItem.DefaultKitchenNotes.Add(note);
                        }
                    }
                }
            }
            return menuItems;
        }

        public List<RestaurantResponse> GetRestaurantsByCategory(string categoryName)
        {
            var result = new List<RestaurantResponse>();

            try
            {
                using var conn = _connectionFactory.GetSqlConnection();               
                string query = @"
                                SELECT 
                                    r.RestaurantId,
                                    r.RestaurantName,
                                    r.Code,
                                    r.Mobile,
                                    r.Tel,
                                    r.WhatsApp,
                                    r.Location,
                                    r.Street,
                                    r.ItemType,
                                    r.SpecialOffer,
                                    emi.Name AS EmiratesName,
                                    con.Name AS CountryName,
                                    r.LogoPath,
                                    r.CoverPicPath
                                FROM Restaurant r
                                INNER JOIN TBL_MenuCategories cat ON r.RestaurantId = cat.RestaurantId
                                LEFT JOIN Emirates emi ON emi.EmiratesId = r.EmiratesId
                                LEFT JOIN Country con ON con.CountryId = r.CountryId
                                WHERE cat.CategoryName = @CategoryName";

                conn.Open();
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CategoryName", categoryName);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                   
                    while (reader.Read())
                    {
                        string restaurantImageUrl = reader["LogoPath"] as string;
                        string coverImageUrl = reader["CoverPicPath"] as string;
                        result.Add(new RestaurantResponse
                        {
                            RestaurantId = Convert.ToInt32(reader["RestaurantId"]),
                            RestaurantName = GetString(reader, "RestaurantName"),
                            Code = GetString(reader, "Code"),
                            Mobile = GetString(reader, "Mobile"),
                            Tel = GetString(reader, "Tel"),
                            Whatsapp = GetString(reader, "WhatsApp"),
                            Location = GetString(reader, "Location"),
                            Street = GetString(reader, "Street"),
                            Emirates = GetString(reader, "EmiratesName"),
                            Country = GetString(reader, "CountryName"),
                            ItemType = GetString(reader, "ItemType"),
                            SpecialOffer = GetString(reader, "SpecialOffer"),
                            RestaurantImageUrl = restaurantImageUrl,
                            CoverImageUrl = coverImageUrl,
                            // Keeping this empty since you don't want items
                            MenuItems = new List<MenuItemsResponse>()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error as per your project standards
                Console.WriteLine($"Error in GetRestaurantsByCategory: {ex.Message}");
            }

            return result;
        }



        public RestaurantResponse GetRestaurantById(int restaurantId)
        {
            RestaurantResponse restaurants = new RestaurantResponse();

            using var conn = _connectionFactory.GetSqlConnection();
            string query = @"SELECT
				                            [Restaurant].[RestaurantName], 
				                            [emi].[name] AS [EmiratesName],
				                            [con].[name] AS [CountryName],
				                            [Restaurant].[CoverPicPath],
				                            [Restaurant].[Location]
	                            FROM		[Restaurant]
	                            LEFT JOIN	[Emirates] [emi] ON [emi].[EmiratesId]=[Restaurant].[EmiratesId]
	                            LEFT  JOIN	[Country] [con] ON [con].[CountryId]=[Restaurant].[CountryId]
	                            WHERE		[Restaurant].[RestaurantId]=@Id";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", restaurantId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string coverImage = reader["CoverPicPath"] as string;
                        restaurants = new RestaurantResponse()
                        {
                            RestaurantName = GetString(reader, "RestaurantName"),
                            Emirates = GetString(reader, "EmiratesName"),
                            Country = GetString(reader, "CountryName"),
                            CoverImageUrl = coverImage,
                            Location = GetString(reader, "Location")
                        };
                    }
                        //restaurants.Add(items);
                }
            }

            return restaurants;
        }

    }
}