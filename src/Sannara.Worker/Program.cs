using System.Net.Sockets;
using System.Text.Json;
using Sannara.Analyzers;

// Processus jetable : il lit UNE demande sur l'entrée standard, répond, puis s'arrête.
// Si un fichier piégé le bloque ou le fait planter, l'application web continue de tourner.

using Stream input = Console.OpenStandardInput();
using Stream output = Console.OpenStandardOutput();

// Mode contrôle : essaie de lire un fichier personnel et de joindre le réseau, pour vérifier que c'est bloqué.
if (args is ["--check", string file, string port])
{
    JsonSerializer.Serialize(output, new IsolationCheck(CanRead(file), CanConnect(int.Parse(port))));
    return;
}

WorkerRequest request = JsonSerializer.Deserialize<WorkerRequest>(input)
    ?? throw new InvalidOperationException("Demande vide.");

WorkerResponse response;
try
{
    response = new WorkerResponse(new ArtifactAnalyzer(request.Settings).Analyze(request.Type, request.Content), null);
}
catch (UnreadableArtifactException e)
{
    response = new WorkerResponse(null, e.Message);
}

JsonSerializer.Serialize(output, response);

static bool CanRead(string file)
{
    try { return File.ReadAllText(file).Length > 0; }
    catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
}

static bool CanConnect(int port)
{
    try
    {
        using var client = new TcpClient();
        return client.ConnectAsync("127.0.0.1", port).Wait(TimeSpan.FromSeconds(3));
    }
    catch (Exception e) when (e is SocketException or AggregateException) { return false; }
}
