using System.Net.Http.Json;

namespace BusBoard.ConsoleApp.Api
{
    public class TFLService
    {
        private TFL _tfl;

        public TFLService(TFL tfl)
        {
            _tfl = tfl;
        }

        public async Task<BusListDto> StopArrivals(string stopCode)
        {
            try
            {
                List<Bus> response = await _tfl.GetArrivals(stopCode);
                response.Sort((b1, b2) => b1.TimeToStation.CompareTo(b2.TimeToStation));
                return new BusListDto() { message = "success", buses = response.Take(5).ToList() };
            }
            catch (Exception ex)
            {
                return new BusListDto() { message = $"{ex.Message}", buses = null };
            }
        }
    }
}