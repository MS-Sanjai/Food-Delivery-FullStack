using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace FoodPortal.helper
{
    public class ApiHelper
    {
        private static readonly string baseURL = "https://localhost:5164/";

        public static async Task<int> UpdateStatus(int orderId, string status)
        {
            using (var client=new HttpClient())
            {
                client.BaseAddress = new Uri(baseURL);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                var request = new { OrderId = orderId, OrderStatus = status };
                var response = await client.PostAsJsonAsync("api/update/order-status", request);
                if(response.IsSuccessStatusCode)
                {
                    int rows=await response.Content.ReadAsAsync<int>();
                    return rows;

                }

            }
            return 0;
        }
    }
}