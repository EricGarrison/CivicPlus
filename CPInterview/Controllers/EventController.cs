
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using CPInterview.Models;

namespace CPInterview.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private AuthToken _authToken = new AuthToken();
        
        public EventController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClient = httpClientFactory.CreateClient();
            _config = config;
        }

        /// <summary>
        /// Authenticate and/or retrieve an auth token
        /// </summary>
        /// <returns></returns>
        private async Task<AuthToken> AuthenticateAsync()
        {
            //Storing the client id and secret in appsettings.json is not secure, but acceptable for this coding exercise.
            //generally the secret would be stored in a secure vault or environment variables
            //The client id would probably be stored in a configuration service or come from user context/login
            var url = $"{_config["URLs:Base"]}{_config["Candidate:ClientId"]}{_config["URLs:Auth"]}";
            var body = new
            {
                clientId = _config["Candidate:ClientId"],
                clientSecret = _config["Candidate:ClientSecret"]
            };
            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var token = doc.RootElement.GetProperty("access_token").GetString();
            var expiresIn = doc.RootElement.GetProperty("expires_in").GetInt32();
            _authToken.Token = token;
            _authToken.SetExpiration(expiresIn);
            return _authToken;
        }

        /// <summary>
        /// Gets the list of events
        /// </summary>
        /// <param name="top">Limits the number of events to get</param>
        /// <param name="skip">Skips older events</param>
        /// <param name="filter">Filters events by title/description</param>
        /// <param name="orderBy">Sets the sorting</param>
        /// <returns></returns>
        [HttpGet("events")]
        public async Task<IActionResult> GetEvents(int top = 20, int skip = 0, string? filter = null, string? orderBy = null)
        {
            if (_authToken.IsExpired)
            {
                await AuthenticateAsync();
            }
            var url = $"{_config["URLs:Base"]}{_config["Candidate:ClientId"]}{_config["URLs:Event"]}?$top={top}&$skip={skip}";
            if (!string.IsNullOrEmpty(filter)) url += $"&$filter={filter}";
            if (!string.IsNullOrEmpty(orderBy)) url += $"&$orderBy={orderBy}";
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authToken.Token);
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            
            var eventResponse = JsonSerializer.Deserialize<EventResponse>(json, options);
            return Ok(eventResponse?.Items ?? Array.Empty<Event>());
        }

        /// <summary>
        /// Gets a specific event by ID
        /// </summary>
        /// <param name="id">The event id to be retrieved</param>
        /// <returns></returns>
        [HttpGet("events/{id}")]
        public async Task<IActionResult> GetEventById(string id)
        {
            if (_authToken.IsExpired)
            {
                await AuthenticateAsync();
            }
            var url = $"{_config["URLs:Base"]}{_config["Candidate:ClientId"]}{_config["URLs:Event"]}/{id}";
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authToken.Token);
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var evt = JsonSerializer.Deserialize<Event>(json);
            return Ok(evt);
        }

        /// <summary>
        /// Saves a new event
        /// </summary>
        /// <param name="evt">Event object to be saved</param>
        /// <returns></returns>
        [HttpPost("events")]
        public async Task<IActionResult> SaveEvent([FromBody] Event evt)
        {
            if (_authToken.IsExpired)
            {
                await AuthenticateAsync();
            }
            var url = $"{_config["URLs:Base"]}{_config["Candidate:ClientId"]}{_config["URLs:Event"]}";
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authToken.Token);
            var content = new StringContent(JsonSerializer.Serialize(evt), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var savedEvent = JsonSerializer.Deserialize<Event>(json);
            return Ok(savedEvent);
        }
    }
}
