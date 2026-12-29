using Azure.AI.OpenAI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using Microsoft.EntityFrameworkCore;

public class UserOutput { public string Message { get; set; } public string Response { get; set; } public string Query { get; set; } public string Payload { get; set; } }
public class ItemSelection { public int Id { get; set; } public string Name { get; set; } }
public class UserData { public Guid WorkflowId { get; set; } public bool Input { get; set; } public string Data { get; set; } = ""; }
public class SignalData { public string SignalType { get; set; } = ""; public string ValueType { get; set; } = ""; public string Value { get; set; } = ""; }
public class Marker { public string Type { get; set; } = ""; public string Message { get; set; } = ""; }
public class DataReceiveService { public Dictionary<string, string> Data { get; set; } }
public class NextStepGeneratedEventArgs : EventArgs { public string NextStep { get; } public NextStepGeneratedEventArgs(string nextStep) { NextStep = nextStep; } }
public class MessageOutEventArgs : EventArgs { public string Message { get; } public MessageOutEventArgs(string message) { Message = message; } }
public class OutlookServerCalendarEvent { public string? Id { get; init; } public string? Subject { get; init; } public OutlookServerDateTimeTimeZone? Start { get; init; } public OutlookServerDateTimeTimeZone? End { get; init; } public OutlookServerLocation? Location { get; init; } public string? BodyPreview { get; init; } }
public class OutlookServerDateTimeTimeZone { public string? DateTime { get; init; } public string? TimeZone { get; init; } }
public class OutlookServerLocation { public string? DisplayName { get; init; } }
public record BookingSlot(DateOnly Date, BookingSlotPeriod Period);
public enum BookingSlotPeriod { Morning, Afternoon }
public record CreateCalendarEventRequest(Guid ConfigurationId, string Subject, DateTime Start, DateTime End, string? Description = null, string? Location = null);

public class NewEntity
{
    public int Id { get; set; }
}

public class SmileDBDbContext : DbContext
{
    public SmileDBDbContext(DbContextOptions<SmileDBDbContext> options) : base(options) { }

    public DbSet<NewEntity> NewEntity { get; set; }
}



public class ExecutorStart : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorStart(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(message);
    }
}
public class ExecutorNew_Executor : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorNew_Executor(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        _output("This Is A Message From The Executor\n(enter nothing to exit)\n\n>");
        _userData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "This Is A Message From The Executor\n(enter nothing to exit)\n\n>" });
        _allUserData.Add(new UserData { WorkflowId = _workflowId, Input = false, Data = "This Is A Message From The Executor\n(enter nothing to exit)\n\n>" });
        _output("");

        return ValueTask.FromResult(message);
    }
}
public class ExecutorOUTPUT : Executor<UserOutput, UserOutput>
{
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly List<UserData> _userData;
    private readonly List<UserData> _allUserData;
    private readonly List<Marker> _markers;
    private readonly Guid _workflowId;
    private readonly Dictionary<string, string> _workflowData;

    public ExecutorOUTPUT(string name, Action<string> output, Action<string> signal, List<UserData> userData, List<UserData> allUserData, List<Marker> markers, Guid workflowId, Dictionary<string, string> workflowData) : base(name)
    {
        _output = output;
        _signal = signal;
        _userData = userData;
        _allUserData = allUserData;
        _markers = markers;
        _workflowId = workflowId;
        _workflowData = workflowData;
    }

    [MessageHandler]
    public override ValueTask<UserOutput> HandleAsync(UserOutput message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(message);
    }
}
public class ConsoleSample
{
    private readonly SmileDBDbContext _data;
    private readonly IChatClient _client;
    private readonly Action<string> _output;
    private readonly Action<string> _signal;
    private readonly Func<string> _input;
    private readonly DataReceiveService _recieve;
    public string InitialMessage { get; } = "Welcome to this Console Test";
    public string Identifier { get; set; } = "";

    public ConsoleSample(SmileDBDbContext data, IChatClient client, Action<string> output, Action<string> signal, Func<string> input, DataReceiveService recieve)
    {
        _data = data;
        _client = client;
        _output = output;
        _signal = signal;
        _input = input;
        _recieve = recieve;
    }

    public ConsoleSample(SmileDBDbContext data, IChatClient client, Action<string> output, Action<string> signal, Func<string> input)
    {
        _data = data;
        _client = client;
        _output = output;
        _signal = signal;
        _input = input;
    }

    public async Task<string> ExecuteAsync(string input)
    {
        var results = new List<string>();
        var _workflowNumber = 0;

        var workflowData = new Dictionary<string, string>();
        workflowData.Add("Identifier", Identifier);

        var allUserData = new List<UserData>();

        if(_recieve != null)
            _recieve.Data = workflowData;

         while(true)
         {
             var items = await SplitQueryIntoItemsAsync(input);
             _workflowNumber = 0;
             foreach (var item in items)
             {
                 ++_workflowNumber;
                 var result = await RunSingleAsync(item, _workflowNumber, workflowData, allUserData);
                 input = _input();
                     results.Add(result);
             }
             if (string.IsNullOrWhiteSpace(input)) break;
     }

        return string.Join("\n", results);
    }

    private async Task<List<string>> SplitQueryIntoItemsAsync(string query)
    {
        try
        {
            var endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT");
            var apiKey   = Environment.GetEnvironmentVariable("AZUREOPENAIKEY");
            var deployment = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT");
            var splitClient = new AzureOpenAIClient(new Uri(endpoint!), new Azure.AzureKeyCredential(apiKey!));
            var chatClient  = splitClient.GetChatClient(deployment!);
            var splitMessages = new List<OpenAI.Chat.ChatMessage>
            {
                OpenAI.Chat.ChatMessage.CreateSystemMessage("You are a query splitter. The user will provide a query that may contain multiple distinct service or product items joined by words like 'and', 'plus', 'also', ',', etc. Your job is to split the query into individual items. Reply with one item per line, with no numbering, bullet points, or extra text. If the query contains only one item, reply with just that item."),
                OpenAI.Chat.ChatMessage.CreateUserMessage(query)
            };
            var splitResponse = await chatClient.CompleteChatAsync(splitMessages);
            var splitText = splitResponse.Value.Content[0].Text?.Trim() ?? query;
            var lines = splitText.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            return lines.Count > 0 ? lines : new List<string> { query };
        }
        catch
        {
            // If AI splitting fails, treat the whole query as one item
            return new List<string> { query };
        }
    }

    private async Task<string> RunSingleAsync(string input, int workflowNumber, Dictionary<string, string> workflowData, List<UserData> allUserData)
    {
        var userData = new List<UserData>();
        var markers = new List<Marker>();
        // allUserData is shared across all RunSingleAsync calls
        var workflowId = Guid.Parse("970d789f-8356-474a-85dc-2426a5530a4f");

        var exec_start = new ExecutorStart("exec_start", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_new_executor = new ExecutorNew_Executor("exec_new_executor", _output, _signal, userData, allUserData, markers, workflowId, workflowData);
        var exec_output = new ExecutorOUTPUT("exec_output", _output, _signal, userData, allUserData, markers, workflowId, workflowData);

        var builder = new WorkflowBuilder((ExecutorBinding)exec_start);
        builder.AddEdge((ExecutorBinding)exec_start, (ExecutorBinding)exec_new_executor);
        builder.AddEdge((ExecutorBinding)exec_new_executor, (ExecutorBinding)exec_output);
        var workflow = builder.Build();
        var run = await InProcessExecution.RunAsync(workflow, new UserOutput { Message = input, Query = input });

        var output = "";
        foreach (var evt in run.NewEvents ?? Enumerable.Empty<WorkflowEvent>())
        {
            if (evt is WorkflowOutputEvent outputEvt && outputEvt.Data is UserOutput userOut)
            {
                output = userOut.Message;
                _output($"[Workflow] Output: {output}");
                _output("");
                break;
            }
        }

        return output;
    }
}
