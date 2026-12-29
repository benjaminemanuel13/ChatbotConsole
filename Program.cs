
using Azure.AI.OpenAI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
var apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
var client = new AzureOpenAIClient(new Uri(endpoint!), new Azure.AzureKeyCredential(apiKey!));
#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
var chatClient = client.GetResponsesClient().AsIChatClient(deployment);
#pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

var connectionString = Environment.GetEnvironmentVariable("SMILE")
    ?? throw new InvalidOperationException("Set SMILE first.");

var options = new DbContextOptionsBuilder<SmileDBDbContext>()
    .UseSqlServer(connectionString)
    .Options;

await using var db = new SmileDBDbContext(options);

var wrk = new ConsoleSample(db, chatClient, Console.Write, Console.Write, Console.ReadLine);
wrk.Identifier = "<put unique identifier here>";

Console.WriteLine(wrk.InitialMessage);
await wrk.ExecuteAsync("");