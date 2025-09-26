using System.Buffers;
using System.Data;
using BusBoard.ConsoleApp.Api;

namespace BusBoard.ConsoleApp;

public class ConsoleApp
{
    private TFLService _tflService;

    public ConsoleApp(TFLService tflService)
    {
        _tflService = tflService;
    }
    public async Task Run()
    {
        bool isQuit = false;
        while (!isQuit)
        {
            Console.WriteLine("Enter a stop code or 'quit' to exit:");
            if (Console.ReadLine().Trim().ToUpper() == "QUIT")
            {
                isQuit = true;
                continue;
            }
            String stopCode = Console.ReadLine().Trim().ToUpper();
            BusListDto busDto = await _tflService.StopArrivals(stopCode);

            if (busDto.buses != null)
            {
                foreach (Bus b in busDto.buses)
                {
                    Console.WriteLine(b.LineName + " stopping at " + b.StationName + " in " + b.TimeToStation/60 + " minutes, towards " + b.DestinationName);
                }
            }
            else
            {
                Console.WriteLine("An error was encountered");
                Console.WriteLine(busDto.message);
            }
        }

    }
}