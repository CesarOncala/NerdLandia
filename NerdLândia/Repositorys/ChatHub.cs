using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace Repositorys
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string usuario, string mensagem)
        {
            await Clients.All.SendAsync("ReceiveMessage", usuario, mensagem);
        }
    }
}