using Microsoft.AspNetCore.SignalR;

namespace LiveScore.Hubs;

public class ScoreHub : Hub
{
    // Пустой. Клиент просто подключается к "/score", 
    // а мы отправляем ему данные извне через IHubContext.
}
