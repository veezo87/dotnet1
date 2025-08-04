# Astra Parser

A .NET 8 ASP.NET Core application with Azure Queue message processing for C#.

## Features

- ASP.NET Core Web API with MVC
- Health check endpoint at `/healthz` for Kubernetes
- Background Azure Queue message processor
- Base64 message decoding support
- Error handling with continuous operation

## Setup

1. Install .NET 8 SDK
2. Update `appsettings.json` with your Azure Storage connection string
3. Run: `dotnet run`

## Configuration

Update the `appsettings.json` file with your Azure Storage connection string:

```json
{
  "AzureQueue": {
    "ConnectionString": "YOUR_AZURE_STORAGE_CONNECTION_STRING",
    "QueueName": "astra-messages"
  }
}
```

## Endpoints

- `GET /healthz` - Health check for Kubernetes
- `GET /health` - Health controller endpoint

## Background Processing

The application starts a background task that continuously:
1. Reads messages from the Azure Queue
2. Decodes base64 messages (if applicable)
3. Prints the first 20 bytes to console
4. Deletes processed messages from the queue
5. Continues running even if errors occur

## Project Structure

- `Program.cs` - ASP.NET Core startup and configuration
- `Services/Parser.cs` - Azure Queue message processing
- `Controllers/HealthController.cs` - Health check endpoint
- `appsettings.json` - Configuration file
- `AstraParser.csproj` - Project file with Azure.Storage.Queues dependency 