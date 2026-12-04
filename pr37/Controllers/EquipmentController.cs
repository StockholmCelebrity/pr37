using Microsoft.AspNetCore.Mvc;
using pr37.Models;
using pr37.Storage;

namespace pr37.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipmentController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            // Загружаем и возвращаем все устройства
            return Ok(EquipmentStorage.Load());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var eq = EquipmentStorage.Load();
            var e = eq.FirstOrDefault(x => x.Id == id);
            if (e == null)
            {
                return NotFound("Оборудование не найдено");
            }
            return Ok(e);
        }

        [HttpGet("available")]
        public IActionResult GetAvailable()
        {
            var eq = EquipmentStorage.Load().Where(x => x.IsRented == true);
            return Ok(eq);
        }

        [HttpGet("rented")]
        public IActionResult GetRented()
        {
            var eq = EquipmentStorage.Load().Where(x => x.IsRented == true);
            return Ok(eq);
        }

        [HttpGet("search")]
        public IActionResult SearchCategory([FromQuery] string category)
        {
            if (category == "")
                return BadRequest("Пустые параметры запроса");
            var eq = EquipmentStorage.Load().Where(x => x.Category == category);
            return Ok(eq);
        }

        [HttpGet("filter")]
        public IActionResult FilterPrice([FromQuery] int maxPrice)
        {
            if (maxPrice <= 0)
                return BadRequest("Кривые параметры запроса");
            var eq = EquipmentStorage.Load().Where(x => x.PricePerDay <= maxPrice);
            return Ok(eq);
        }

        [HttpPost]
        public IActionResult AddEquipment([FromBody] Equipment e)
        {
            if (string.IsNullOrWhiteSpace(e.Title) ||
                string.IsNullOrWhiteSpace(e.SerialNumber) ||
                e.PricePerDay < 0)
                return BadRequest("Кривые параметры");
            var eq = EquipmentStorage.Load();
            e.Id = eq.Max(x => x.Id) + 1;
            eq.Add(e);
            EquipmentStorage.Save(eq);
            return Ok(eq);

        }

        [HttpDelete("{id:int}")]
        public IActionResult DelEquipment(int id)
        {
            var eq = EquipmentStorage.Load();
            var e = eq.FirstOrDefault(x => x.Id == id);
            if (e == null)
                return NotFound("Оборудование не найдено");
            eq.Remove(e);
            EquipmentStorage.Save(eq);
            return NoContent();
        }

    }
}
