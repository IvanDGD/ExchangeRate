using Microsoft.AspNetCore.SignalR;
using ExchangeRate.Hubs;
using System.Threading;

namespace ExchangeRate.Services
{
    public class CurrencyService
    {
        private readonly IHubContext<ExchangeHub> _hubContext;
        private Timer? timer;
        private readonly Random _random = new();
        private double usd = 1.05;
        private double grn = 0.85;

        public CurrencyService(IHubContext<ExchangeHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public void Start()
        {
            timer = new Timer(UpdateRates, null, 0, 2000);
        }

        private async void UpdateRates(object? state)
        {
            usd += (_random.NextDouble() - 0.5) * 0.02;
            grn += (_random.NextDouble() - 0.5) * 0.02;

            var rates = new
            {
                USD_EUR = Math.Round(usd, 3),
                UAH_EUR = Math.Round(grn, 3),
                Updated = DateTime.Now.ToString("HH:mm:ss")
            };

            await _hubContext.Clients.All.SendAsync("ReceiveRates", rates);
        }
    }
}
