using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProyectoPoWBackend.Models;
using System.Text.Json.Nodes;

namespace ProyectoPoWBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExternalMoviesController : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult> GetMovies()
        {
            object? body = null;
            String responseBody;

            HttpClient client = new HttpClient();
            HttpRequestMessage httpRequest = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://api.themoviedb.org/3/movie/popular?language=es-US&page=1"),
                Headers = {
                    { "accept", "application/json" },
                    { "Authorization", "Bearer eyJhbGciOiJIUzI1NiJ9.eyJhdWQiOiJiZTBiMjBlMjMwZjQ1OGQxOTY2ODIwYmUzZTA5MWZiMyIsIm5iZiI6MTc1NjcyNjAzNS4yNjgsInN1YiI6IjY4YjU4MzEzZmNkNDdjMmVkOTNmMDVhNSIsInNjb3BlcyI6WyJhcGlfcmVhZCJdLCJ2ZXJzaW9uIjoxfQ.rvbbEySKWdWjY0G5wNhSSgRHOcbzHiwl8aBBFhOGZLk" },
                },
            };

            using (var response = await client.SendAsync(httpRequest))
            {
                //await response.Content.ReadAsStringAsync()
                response.EnsureSuccessStatusCode();
                responseBody = "{'hola': 'mundo'}";

                body = JsonConvert.DeserializeObject(responseBody);
            }

            if (body != null)
            {
                return Ok(body);
            }
            else
            {
                return BadRequest();
            }
        }
    }
}
