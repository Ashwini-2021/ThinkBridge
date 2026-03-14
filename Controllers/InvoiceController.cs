using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace BuggyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetInvoice()
        {
            List<Item> items = new List<Item>();

             var connectionString = "Data Source=invoice.db";

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT Name, Price
                    FROM InvoiceItems;
                ";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Item it= new Item();
                        it.Name=reader.GetString(0);
                        it.Price=Convert.ToDouble(reader.GetDecimal(1));
                        items.Add(it);
                    }
                }
            }

            if (items.Count > 0)
            {
                return Ok(new { items });
            }

            return NotFound("No invoice found");
        }

        public class Item
        {
            public string Name { get; set; }
            public double Price { get; set; }
        }
    }
}