using Microsoft.AspNetCore.SignalR;

namespace HeavyGo_Project.Hubs

{
    public class LocationHub : Hub
    {
        public async Task SendLocation(double latitude, double longitude)
        {
            await Clients.Others.SendAsync("ReceiveLocation", latitude, longitude);
        }
    }
}
