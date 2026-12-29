using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Sannara.Analyzers;
using Sannara.Domain;

namespace Sannara.Web;

public interface IArtifactAnalysisClient
{
    Task<ArtifactAnalysis> AnalyzeAsync(ArtifactType type, byte[] content, CancellationToken cancellation = default);

    Task<Isolation> GetIsolationAsync();
}

public enum Isolation
{
    /// <summary>Processus séparé, sans accès aux fichiers personnels ni au réseau.</summary>
    Full,

    /// <summary>Processus séparé, limité en temps et en mémoire, mais avec les droits de l'utilisateur.</summary>
    Partial
}

/// <summary>
/// Confie chaque analyse à un processus séparé, arrêté de force s'il dépasse le temps ou la mémoire prévus.
/// </summary>
public class WorkerClient : IArtifactAnalysisClient
{
    private const string Failure = "L'analyse a échoué ou pris trop de temps. Ce fichier est peut-être piégé : ne l'ouvrez pas.";

    private readonly AnalyzerSettings _settings;
    private readonly TimeSpan _timeout;
    private readonly SemaphoreSlim _slots = new(4); // quatre analyses à la fois au maximum
    private readonly Lazy<Task<Isolation>> _isolation;

    public WorkerClient(AnalyzerSettings settings, TimeSpan timeout)
    {
        _settings = settings;
        _timeout = timeout;
        _isolation = new(MeasureIsolationAsync);
    }

    /// <summary>Raison d'une isolation partielle, pour le diagnostic.</summary>
    public string? IsolationProblem { get; private set; }

    public Task<Isolation> GetIsolationAsync() => _isolation.Value;

    public async Task<ArtifactAnalysis> AnalyzeAsync(
        ArtifactType type, byte[] content, CancellationToken cancellation = default)
    {
        bool sandboxed = await GetIsolationAsync() == Isolation.Full;

        await _slots.WaitAsync(cancellation);
        try
        {
            return await RunAsync(sandboxed, new WorkerRequest(type, content, _settings), cancellation);
        }
        finally
        {
            _slots.Release();
        }
    }

    private async Task<ArtifactAnalysis> RunAsync(bool sandboxed, WorkerRequest request, CancellationToken cancellation)
    {
        using WorkerProcess worker = WorkerProcess.Start(sandboxed);
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        limit.CancelAfter(_timeout);
        using var stop = limit.Token.Register(worker.Dispose); // débloque aussi une lecture en attente

        try
        {
            await JsonSerializer.SerializeAsync(worker.Input, request, cancellationToken: limit.Token);
            worker.Input.Close();

            var response = await JsonSerializer.DeserializeAsync<WorkerResponse>(worker.Output, cancellationToken: limit.Token);

            return response?.Analysis ?? throw new UnreadableArtifactException(response?.Error ?? Failure);
        }
        catch (Exception e) when (!cancellation.IsCancellationRequested
            && e is IOException or JsonException or OperationCanceledException or ObjectDisposedException or InvalidOperationException)
        {
            throw new UnreadableArtifactException(Failure);
        }
    }

    /// <summary>
    /// Ne suppose rien : demande au processus enfermé de lire un fichier personnel et de joindre un serveur local.
    /// L'isolation n'est « complète » que si les deux échouent.
    /// </summary>
    private async Task<Isolation> MeasureIsolationAsync()
    {
        if (!OperatingSystem.IsWindows())
        {
            IsolationProblem = "Le bac à sable n'est disponible que sous Windows.";
            return Isolation.Partial;
        }

        string file = Path.Combine(Path.GetTempPath(), $"sannara-{Guid.NewGuid():N}.txt");
        using var server = new TcpListener(IPAddress.Loopback, 0);

        try
        {
            await File.WriteAllTextAsync(file, "contenu personnel");
            server.Start();

            using WorkerProcess worker = WorkerProcess.Start(sandboxed: true,
                "--check", file, ((IPEndPoint)server.LocalEndpoint).Port.ToString());
            var check = await JsonSerializer.DeserializeAsync<IsolationCheck>(worker.Output)
                .AsTask().WaitAsync(TimeSpan.FromSeconds(30));

            if (check is { CanReadFiles: false, CanUseNetwork: false })
                return Isolation.Full;

            IsolationProblem = $"Le bac à sable laisse passer : {check}";
        }
        catch (Exception e)
        {
            // Mieux vaut une isolation partielle, et affichée comme telle, qu'une application en panne.
            IsolationProblem = $"Le bac à sable ne démarre pas : {e.GetType().Name}, {e.Message}";
        }
        finally
        {
            File.Delete(file);
        }

        return Isolation.Partial;
    }
}
