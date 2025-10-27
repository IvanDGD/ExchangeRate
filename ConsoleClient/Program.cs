using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        var connection = new HubConnectionBuilder()
            .WithUrl("http://localhost:5087/exchange")
            .WithAutomaticReconnect()
            .Build();

        connection.On<object>("ReceiveRates", rates =>
        {
            Console.Clear();
            Console.WriteLine("Exchange now:");

            var json = JsonSerializer.Serialize(rates, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(json);

        });

        await connection.StartAsync();
        Console.WriteLine("Connected to hub. Waiting for rates...");

        await Task.Delay(-1);
    }
}
