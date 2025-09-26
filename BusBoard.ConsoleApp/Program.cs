using System;
using System.Threading.Tasks;
using BusBoard.ConsoleApp.Api;
using Microsoft.Extensions.Configuration;
// Console.WriteLine("Welcome to BusBoard Console App!");   //tlns example

namespace BusBoard.ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            IConfigurationRoot config = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();

            string? tflKey = config["Tflkey"];

            if (!String.IsNullOrEmpty(tflKey))
            {
                TFL tfl = new TFL(config["Tflkey"]);
                TFLService tFLService = new TFLService(tfl);
                ConsoleApp app = new ConsoleApp(tFLService);
                await app.Run();
            }
            else
            {
                Console.WriteLine("Missing api, attempt to contact an admin");
            }

        }
    }
}
