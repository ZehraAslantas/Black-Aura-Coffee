using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BlackAuraCoffee.Api.Hubs;

[Authorize]
public class OrderHub : Hub
{
    public const string CashiersGroup = "Cashiers";

    public override async Task OnConnectedAsync()
    {
        if (Context.User!.IsInRole("Kasa") || Context.User.IsInRole("Yonetici"))
            await Groups.AddToGroupAsync(Context.ConnectionId, CashiersGroup);

        await base.OnConnectedAsync();
    }
}