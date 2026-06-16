using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System.Net.Http.Json;
using System;

namespace NexusApi.Application.Services.Discord;

public class DiscordBotService : IHostedService
{
    private readonly DiscordSocketClient _client;
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public DiscordBotService(IConfiguration configuration)
    {
        _configuration = configuration;

        _client = new DiscordSocketClient(new DiscordSocketConfig
        {
            GatewayIntents =
                GatewayIntents.Guilds |
                GatewayIntents.GuildMessages |
                GatewayIntents.MessageContent
        });

        _httpClient = new HttpClient();
    }

    public async System.Threading.Tasks.Task StartAsync(CancellationToken cancellationToken)
    {

        _client.Log += Log;

        _client.Ready += Ready;

        _client.MessageReceived += MessageReceived;

        string token = _configuration["Discord:BotToken"]!;

        await _client.LoginAsync(TokenType.Bot, token);

        await _client.StartAsync();
    }

    public async System.Threading.Tasks.Task StopAsync(CancellationToken cancellationToken)
    {
        await _client.StopAsync();
    }

    private System.Threading.Tasks.Task Ready()
    {
        Console.WriteLine("Discord bot online!");
        return System.Threading.Tasks.Task.CompletedTask;
    }

    private async System.Threading.Tasks.Task MessageReceived(SocketMessage message)
    {
        if (message.Author.IsBot)
            return;

        Console.WriteLine($"Mensagem recebida: {message.Content}");

        var payload = new
        {
            content = message.Content,
            author = message.Author.Username,
            channel = message.Channel.Name,
            createdAt = message.Timestamp
        };

        try
        {
            string webhookUrl = _configuration["Discord:N8nWebhook"]!;

            var response = await _httpClient.PostAsJsonAsync(
                webhookUrl,
                payload
            );

            Console.WriteLine($"Webhook enviado: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private System.Threading.Tasks.Task Log(LogMessage msg)
    {
        Console.WriteLine(msg.ToString());
        return System.Threading.Tasks.Task.CompletedTask;
    }
}