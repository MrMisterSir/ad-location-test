using Microsoft.AspNetCore.Mvc;

namespace test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AdController : ControllerBase
    {
        private static Dictionary<string, string[]> Data = new Dictionary<string, string[]>();

        [HttpGet]
        public IActionResult Get([FromQuery]string location)
        {
            if (string.IsNullOrWhiteSpace(location))
                return BadRequest("Локация не указана");
            string[] result = Data
                .Where(kv => kv.Value.Any(v => location.StartsWith(v, StringComparison.OrdinalIgnoreCase)))
                .Select(kv => kv.Key)
                .ToArray();
            return Ok(result);
        }
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл отсутствует");

            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            var content = await reader.ReadToEndAsync();
            var dict = new Dictionary<string, string[]>();

            try
            {
                var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var line in lines)
                {
                    var parts = line.Split(':', 2);

                    var key = parts[0].Trim();
                    var values = parts[1]
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(v => v.Trim())
                        .ToArray();

                    dict[key] = values;
                }

                Data = dict;
                return Ok("Данные обновлены");
            }
            catch
            {
                return BadRequest("Некорректный формат файла");
            }
        }
    }
}