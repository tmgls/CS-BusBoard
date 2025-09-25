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
            Console.WriteLine("Enter a stop code");

            if (!String.IsNullOrEmpty(tflKey))
            {
                TFL tfl = new TFL(config["Tflkey"]);
                String stopCode = Console.ReadLine().Trim().ToUpper();
                var res = await tfl.GetArrivals(stopCode);
                Console.WriteLine(res);
            }
            else
            {
                Console.WriteLine("Missing api, attempt to contact an admin");
            }
        }
    }
}
