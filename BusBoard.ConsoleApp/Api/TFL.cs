using System.Net.Http.Json;

namespace BusBoard.ConsoleApp.Api
{
    public class TFL
    {
        private string _tflkey;

        public TFL(string apiKey)
        {
            this._tflkey = apiKey;
        }

        public async Task<string> GetArrivals(string stopCode)
        {
            HttpClient client = new HttpClient();
            string url = $"https://api.tfl.gov.uk/StopPoint/{stopCode}/Arrivals";
            if (!String.IsNullOrEmpty(_tflkey))
            {
                url += $"?app_key={_tflkey}";
            }
            var response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var responseArray = await response.Content.ReadAsByteArrayAsync();
                string responseString = System.Text.Encoding.UTF8.GetString(responseArray);
                return responseString;

            }
            else
            {
                return "";
            }
        }
    }
}