<%@ WebHandler Language="C#" Class="MenuImageHandler" %>

using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using FoodPortal.SqlHelper;  // Make sure this matches your namespace for DatabaseHelper

public class MenuImageHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "image/jpeg"; // Default fallback

        if (!int.TryParse(context.Request.QueryString["id"], out int menuItemId) || menuItemId <= 0)
        {
            SendPlaceholder(context);
            return;
        }

        try
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT Image, ImageContentType 
                  FROM TBL_MenuItems 
                  WHERE MenuItemId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", menuItemId);
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SequentialAccess))
                {
                    if (rdr.Read())
                    {
                        if (!rdr.IsDBNull(0))
                        {
                            byte[] bytes = (byte[])rdr[0];
                            string contentType = rdr.GetString(1);

                            context.Response.ContentType = contentType;
                            context.Response.BinaryWrite(bytes);
                            context.Response.End();
                            return;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Optional: Log the error (e.g., to Event Log or file)
            // System.Diagnostics.EventLog.WriteEntry("MenuImageHandler", ex.Message);
        }

        // If no image found or error → serve built-in placeholder
        SendPlaceholder(context);
    }

    private void SendPlaceholder(HttpContext context)
    {
        // Built-in 80x80 gray placeholder with "No Image" text (PNG)
        string base64 = "iVBORw0KGgoAAAANSUhEUgAAAFAAAABQCAIAAAABc2X6AAACoklEQVR4nO2azWviQBTA30xEEOpHiiRCmgii0movNbn3Py+5l14KaWz8QNFC0WqsUITYZHoYkGV3Kd1ou+X1/Q5hZpI3vB9vZpJD2GAwgJ8E/98JfDUkjB0Sxg4JY4eEsUPC2CFh7JAwdkgYOySMHRLGDgljh4SxQ8LYIWHskDB2SBg7JIyd9MJXV1c3Nze7ruu67zz8/t2vJL0w51wIEYbhAbP5AjL7BNdqteFwaNv2biSKIs/z4jhWFKXdbmez2d9CXNfVNC0Mw2q1ulqtnp+fTdO0LOvl5cX3/e12axiGZVlRFMluLpd7enq6vLzcbrf39/dRFCVJ0mw2C4VCupz32sPHx8cA8GuRgyCoVCqO41QqlSAI/gxJksQwDNu2u92uZVm2bY/HYwCYTCb1et1xHNnt9Xq6rjuOo2laHMdyxDTNTqdzfn7u+37qnPeqMADUarXBYOA4juyGYdhqtQBA1/V+v//XkEKhwBjjnOfzecaY9Gk0Go+Pj/P5/PX1FQCWy+XZ2RkAlMtlxhgALBaLzWYjZ4jjWAghx/+VfYVVVWWMLZfLDz7POZeJ7hqS29tbTdMsy5pOpwAghJDjQgjZFkJcXFzIg2O1WqWzhYO8luROlm1VVWezGQDMZjNVVT8+yXq91nVdlg4AisXifD4HAHkFgFKpJGdeLBaj0Sh1tvtWGABUVeWcJ0kCAI1G4+7ubjqdKooi1/YHOTk5ub6+zufzmUxGHkue500mk2KxqCgKADSbTd/3Hx4eGGNytaeDfc9/LT3Pq1arR0dH6/U6CILdGbE/B6jwZ2CaZrfbVRQlSZLT09MDzvxNK/x50Lc0dkgYOySMHRLGDgljh4SxQ8LYIWHskDB2SBg7JIwdEsYOCWOHhLFDwtghYez8OOE3pNACllRL2MIAAAAASUVORK5CYII=";
        byte[] bytes = Convert.FromBase64String(base64);

        context.Response.ContentType = "image/png";
        context.Response.BinaryWrite(bytes);
        context.Response.End();
    }

    public bool IsReusable => false;
}