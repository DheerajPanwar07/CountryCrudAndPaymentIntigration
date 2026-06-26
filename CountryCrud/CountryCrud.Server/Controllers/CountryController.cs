using CountryCrud.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace CountryCrud.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : ControllerBase
    {
        private static List<Country> _countries = new List<Country>
        {
            new Country { Id = 1, Name = "India",         Code = "IN", Capital = "New Delhi",    Population = 1428627663 },
            new Country { Id = 2, Name = "United States", Code = "US", Capital = "Washington DC", Population = 331893745  },
            new Country { Id = 3, Name = "China",         Code = "CN", Capital = "Beijing",       Population = 1425671352 },
            new Country { Id = 4, Name = "Brazil",        Code = "BR", Capital = "Brasília",      Population = 215313498  },
            new Country { Id = 5, Name = "Germany",       Code = "DE", Capital = "Berlin",        Population = 83794000   },
            new Country { Id = 6, Name = "Australia",     Code = "AU", Capital = "Canberra",      Population = 26439111   },
            new Country { Id = 7, Name = "Nigeria",       Code = "NG", Capital = "Abuja",         Population = 223804632  },
            new Country { Id = 8, Name = "Japan",         Code = "JP", Capital = "Tokyo",         Population = 125124989  },
        };

        private static int _nextId = 9;

        [HttpGet]
        public IActionResult GetAll() => Ok(_countries);

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var country = _countries.FirstOrDefault(c => c.Id == id);
            return country == null ? NotFound() : Ok(country);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Country country)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            country.Id = _nextId++;
            _countries.Add(country);
            return CreatedAtAction(nameof(GetById), new { id = country.Id }, country);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Country country)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = _countries.FirstOrDefault(c => c.Id == id);
            if (existing == null) return NotFound();

            existing.Name = country.Name;
            existing.Code = country.Code;
            existing.Capital = country.Capital;
            existing.Population = country.Population;

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var country = _countries.FirstOrDefault(c => c.Id == id);
            if (country == null) return NotFound();

            _countries.Remove(country);
            return NoContent();
        }
    }
}
