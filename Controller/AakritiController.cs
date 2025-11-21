using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using AakritiAI.Helper;
using AakritiAI.Models;

namespace AakritiAI.Controller
{

    [Route("api/")]
    [ApiController]
    public class AakritiController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly DAUtils _daUtil;

        public AakritiController(IConfiguration config, DAUtils daUtil)
        {
            _config = config;
            _daUtil = daUtil;
            _httpClient = new HttpClient();
        }

        [HttpGet]
        public IActionResult Test()
        {
            string result = "API Workeing Properly";

            return Ok(result);
        }

        [HttpPost("UserLogin")]
        public IActionResult UserLogin([FromBody] ClerkUser user)
        {
            try
            {
                int maxTokens = _daUtil.GetOrCreateUser(user.Email, user.Name);
                return Ok(new { success = true, maxTokens });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("GetAakritiPrompts")]
        public ActionResult<List<AakritiAIPrompts>> GetPrompts()
        {
            var prompts = _daUtil.GetAakritiPrompts();
            return Ok(prompts);
        }

        //[HttpPost("Generate")]
        //public async Task<IActionResult> Generate([FromForm] string prompt, [FromForm] List<IFormFile> images)
        //{
        //    try
        //    {
        //        // 🧠 Gemini API Key from appsettings.json
        //        var apiKey = _config["Gemini:ApiKey"];
        //        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        //        // Convert uploaded images to base64
        //        var base64Images = new List<object>();
        //        foreach (var img in images)
        //        {
        //            using var ms = new MemoryStream();
        //            await img.CopyToAsync(ms);
        //            var base64 = Convert.ToBase64String(ms.ToArray());
        //            base64Images.Add(new
        //            {
        //                inlineData = new
        //                {
        //                    mimeType = img.ContentType,
        //                    data = base64
        //                }
        //            });
        //        }

        //        // Gemini API payload
        //        var requestBody = new
        //        {
        //            contents = new[]
        //            {
        //            new {
        //                role = "user",
        //                parts = new object[]
        //                {
        //                    new { text = prompt },
        //                }.Concat(base64Images).ToArray()
        //            }
        //        }
        //        };

        //        var json = JsonSerializer.Serialize(requestBody);
        //        var response = await _httpClient.PostAsync(
        //            "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash-latest:generateContent",
        //            new StringContent(json, Encoding.UTF8, "application/json")
        //        );

        //        var responseBody = await response.Content.ReadAsStringAsync();

        //        if (!response.IsSuccessStatusCode)
        //            return BadRequest(responseBody);

        //        // Parse image data
        //        using var doc = JsonDocument.Parse(responseBody);
        //        var imageBase64 = doc.RootElement
        //            .GetProperty("candidates")[0]
        //            .GetProperty("content")
        //            .GetProperty("parts")[0]
        //            .GetProperty("inlineData")
        //            .GetProperty("data")
        //            .GetString();

        //        var mimeType = "image/png";
        //        var imageUrl = $"data:{mimeType};base64,{imageBase64}";

        //        return Ok(new { imageUrl });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = ex.Message });
        //    }
        //}

        [HttpPost("Generate")]
        public async Task<IActionResult> Generate(
            [FromForm] string prompt,
            [FromForm] List<IFormFile> images)
        {
            try
            {
                var apiKey = _config["Gemini:ApiKey"];

                // ❌ Remove this line – wrong auth
                // _httpClient.DefaultRequestHeaders.Authorization = ...

                var base64Images = new List<object>();
                foreach (var img in images)
                {
                    using var ms = new MemoryStream();
                    await img.CopyToAsync(ms);

                    base64Images.Add(new
                    {
                        inlineData = new
                        {
                            mimeType = img.ContentType,
                            data = Convert.ToBase64String(ms.ToArray())
                        }
                    });
                }

                var requestBody = new
                {
                    contents = new[]
                    {
                new {
                    role = "user",
                    parts = new object[]
                    {
                        new { text = prompt }
                    }.Concat(base64Images).ToArray()
                }
            }
                };

                var json = JsonSerializer.Serialize(requestBody);

                var url =
                    $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash-image:generateContent?key={apiKey}";

                var response = await _httpClient.PostAsync(
                    url,
                    new StringContent(json, Encoding.UTF8, "application/json"));

                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return BadRequest(responseBody);

                //var doc = JsonDocument.Parse(responseBody);
                //var part = doc.RootElement
                //    .GetProperty("candidates")[0]
                //    .GetProperty("content")
                //    .GetProperty("parts")[0];

                //var imageData = part.GetProperty("inlineData").GetProperty("data").GetString();
                //var mime = part.GetProperty("inlineData").GetProperty("mimeType").GetString();

                //return Ok(new { imageUrl = $"data:{mime};base64,{imageData}" });

                using var doc = JsonDocument.Parse(responseBody);

                var parts = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")
                    .EnumerateArray();

                JsonElement? imagePart = null;

                foreach (var p in parts)
                {
                    if (p.TryGetProperty("inlineData", out var inlineData))
                    {
                        imagePart = p;
                        break;
                    }
                }

                if (imagePart == null)
                    return BadRequest("No inlineData (image) returned from Gemini.");

                var mime = imagePart.Value.GetProperty("inlineData").GetProperty("mimeType").GetString();
                var data = imagePart.Value.GetProperty("inlineData").GetProperty("data").GetString();

                return Ok(new { imageUrl = $"data:{mime};base64,{data}" });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

    }
}
