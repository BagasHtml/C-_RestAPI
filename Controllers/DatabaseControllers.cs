using Microsoft.AspNetCore.Mvc;
using MySqlConnector;


public class DatabaseControllers : Controller
{
    [HttpGet("/health")]
    public IActionResult Connection()
    {
        var koneksi = "Server=localhost;Port=3306;Database=User_Product;User=root;Password=;";

        try
        {
            using var db = new MySqlConnection(koneksi);
            db.Open();

            return Ok(new { message = "Koneksi berhasil tersambung ke database: ", database = db.Database });
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "Koneksi database error!" });
        }
    }
}
