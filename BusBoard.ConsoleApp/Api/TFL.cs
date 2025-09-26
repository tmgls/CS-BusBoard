using System.Net.Http.Json;

namespace BusBoard.ConsoleApp.Api
{
    public class TFL
    {
        private string _tflkey;
        private HttpClient _client;

        public TFL(string apiKey)
        {
            this._tflkey = apiKey;
            _client = new HttpClient();
            _client.BaseAddress = new Uri("https://api.tfl.gov.uk/");
            // _client.DefaultRequestHeaders.Add("app_key", apiKey);
        }

        public async Task<List<Bus>> GetArrivals(string stopCode)
        {
            Console.WriteLine($"StopPoint/{stopCode}/Arrivals/?app_key={_tflkey}");
            using var response = await _client.GetAsync($"StopPoint/{stopCode}/Arrivals/?app_key={_tflkey}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<Bus>>();
            }
            else
            {
                throw new Exception($"TFL returned {(int)response.StatusCode}");
            }
        }
    }
}