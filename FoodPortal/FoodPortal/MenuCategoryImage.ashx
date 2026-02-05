<%@ WebHandler Language="C#" Class="MenuCategoryImage" %>

using System;
using System.Web;
using System.Data.SqlClient;
using FoodPortal.SqlHelper;
using System.IO;

namespace FoodPortal.Restaurant
{
    public class MenuCategoryImage : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string cid = context.Request.QueryString["cid"];

            if (string.IsNullOrEmpty(cid) || !int.TryParse(cid, out int categoryId))
            {
                context.Response.StatusCode = 404;
                return;
            }

            string imagePath = null;
            string contentType = "image/jpeg"; // fallback

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT ImagePath, ImageContentType 
                      FROM TBL_MenuCategories 
                      WHERE CategoryId = @id AND IsActive = 1", con))
                {
                    cmd.Parameters.AddWithValue("@id", categoryId);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            imagePath = r["ImagePath"] as string;
                            contentType = r["ImageContentType"] as string ?? "image/jpeg";
                        }
                    }
                }
            }

            if (string.IsNullOrEmpty(imagePath))
            {
                context.Response.StatusCode = 404;
                return;
            }

            string physicalPath = context.Server.MapPath(imagePath);

            if (!File.Exists(physicalPath))
            {
                context.Response.StatusCode = 404;
                return;
            }

            context.Response.ContentType = contentType;
            context.Response.Cache.SetCacheability(HttpCacheability.Public);
            context.Response.Cache.SetExpires(DateTime.Now.AddDays(7)); // good caching
            context.Response.TransmitFile(physicalPath);
        }

        public bool IsReusable => false;
    }
}