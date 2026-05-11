using System.Data.OleDb;
using Microsoft.AspNetCore.Mvc;
using WebApplication9.Models;

namespace WebApplication9.Controllers
{
    public class HomeController : Controller
    {
        string connectionString =
@"Provider=Microsoft.ACE.OLEDB.12.0;
Data Source=C:\Users\hp\OneDrive\Documents\NewsPortal.accdb";

        public IActionResult Index(string category, string sort)
        {
            List<News> newsList = new List<News>();

            using (OleDbConnection con = new OleDbConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM News";

                if (!string.IsNullOrEmpty(category))
                {
                    query += " WHERE Category = ?";
                }

                if (sort == "latest")
                {
                    query += " ORDER BY PublishDate DESC";
                }

                OleDbCommand cmd = new OleDbCommand(query, con);

                if (!string.IsNullOrEmpty(category))
                {
                    cmd.Parameters.AddWithValue("?", category);
                }

                OleDbDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    newsList.Add(new News
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        Summary = reader["Summary"].ToString(),
                        Content = reader["Content"].ToString(),
                        ImageUrl = reader["ImageUrl"].ToString(),
                        PublishDate = Convert.ToDateTime(reader["PublishDate"]),
                        Category = reader["Category"].ToString(),
                        ExternalUrl = reader["ExternalUrl"].ToString()
                    });
                }
            }

            return View(newsList);
        }
        public IActionResult Details(int id)
        {
            News news = null;

            using (OleDbConnection con = new OleDbConnection(connectionString))
            {
                con.Open();

                OleDbCommand cmd =
                    new OleDbCommand("SELECT * FROM News WHERE Id = ?", con);

                cmd.Parameters.AddWithValue("?", id);

                OleDbDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    news = new News
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        Summary = reader["Summary"].ToString(),
                        Content = reader["Content"].ToString(),
                        ImageUrl = reader["ImageUrl"].ToString(),
                        PublishDate = Convert.ToDateTime(reader["PublishDate"]),
                        Category = reader["Category"].ToString()
                    };
                }
            }

            if (news == null)
                return Content("Bu ID ilə xəbər tapılmadı!");

            return View(news);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(News model, IFormFile ImageFile)
        {
            DateTime publishDate = model.PublishDate;

            if (publishDate == default)
            {
                publishDate = DateTime.Now;
            }
            string imagePath = "";

            if (ImageFile != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);

                string path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images",
                    fileName
                );

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                imagePath = "images/" + fileName;
            }

            using (OleDbConnection con = new OleDbConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO News 
(Title, Summary, Content, ImageUrl, PublishDate, Category, ExternalUrl)
VALUES (?, ?, ?, ?, ?, ?, ?);";

                OleDbCommand cmd = new OleDbCommand(query, con);

                cmd.Parameters.AddWithValue(" ? ", model.Title);
                cmd.Parameters.AddWithValue("?", model.Summary);
                cmd.Parameters.AddWithValue("?", model.Content);
                cmd.Parameters.AddWithValue("?", imagePath);
                cmd.Parameters.AddWithValue("?", publishDate);
                cmd.Parameters.AddWithValue("?", model.Category);
                cmd.Parameters.AddWithValue("?", model.ExternalUrl);

                cmd.ExecuteNonQuery();
            }

                return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            using (OleDbConnection con = new OleDbConnection(connectionString))
            {
                con.Open();

                OleDbCommand cmd =
                    new OleDbCommand("DELETE FROM News WHERE Id = ?", con);

                cmd.Parameters.AddWithValue("?", id);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
        public IActionResult Gallery()
        {
            List<News> newsList = new List<News>();

            using (OleDbConnection con = new OleDbConnection(connectionString))
            {
                con.Open();

                OleDbCommand cmd =
                    new OleDbCommand("SELECT * FROM News", con);

                OleDbDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    newsList.Add(new News
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        ImageUrl = reader["ImageUrl"].ToString()
                    });
                }
            }

            return View(newsList);
        }
        public IActionResult Contact()
        {
            return View();
        }
    }
}