using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace MyWebApp.Pages
{
    public class AssistantModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AssistantModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public string? UserInput { get; set; }

        public string AIResponse { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task OnPostAsync()
        {
            if (!string.IsNullOrEmpty(UserInput))
            {
                try
                {
                    var client = _httpClientFactory.CreateClient();
                    var apiUrl = "http://127.0.0.1:5000/run-assistant";

                    var response = await client.PostAsJsonAsync(apiUrl, new { message = UserInput });
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
                        AIResponse = json.GetProperty("output").GetString() ?? "No response";
                    }
                    else
                    {
                        AIResponse = $"Error: {response.StatusCode}";
                    }
                }
                catch (Exception ex)
                {
                    AIResponse = $"Error: {ex.Message}";
                }
            }
        }
    }
}
