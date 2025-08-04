using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace AstraParser.Services;

public static class Parser
{
    private static readonly string? connectionString;
    private static readonly string? queueName;
    private static readonly QueueClient? queueClient;

    // Static constructor to initialize configuration once
    static Parser()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        connectionString = configuration["AzureQueue:ConnectionString"];
        queueName = configuration["AzureQueue:QueueName"];

        if (!string.IsNullOrEmpty(connectionString) && !string.IsNullOrEmpty(queueName))
        {
            queueClient = new QueueClient(connectionString, queueName);
        }
    }

    public static async Task StartParse()
    {
        while (true)
        {
            try
            {
                await Parse();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in parser: {ex.Message}");
            }
        }
    }

    private static async Task Parse()
    {
        if (queueClient == null)
        {
            Console.WriteLine("Azure queue configuration is missing");
            await Task.Delay(5000);
            return;
        }

        // Dequeue messages in a loop
        while (true)
        {
            var message = await queueClient.ReceiveMessageAsync();

            if (message.Value != null)
            {
                try
                {
                    string messageText = message.Value.MessageText;

                    // Try to decode as base64 first
                    byte[] messageBytes;
                    try
                    {
                        messageBytes = Convert.FromBase64String(messageText);
                    }
                    catch
                    {
                        messageBytes = Encoding.UTF8.GetBytes(messageText);
                    }

                    // Print the first 20 bytes
                    Console.WriteLine("First 20 bytes of message:");
                    for (int i = 0; i < Math.Min(20, messageBytes.Length); i++)
                    {
                        Console.Write($"{messageBytes[i]:X2} ");
                    }
                    Console.WriteLine();

                    // Delete the message from the queue
                    await queueClient.DeleteMessageAsync(message.Value.MessageId, message.Value.PopReceipt);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing message: {ex.Message}");
                }
            }
            else
            {
                // No messages in queue, wait a bit before checking again
                await Task.Delay(5000);
            }
        }
    }
}
