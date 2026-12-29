using Sannara.Domain;

namespace Sannara.Analyzers;

// Messages échangés en JSON entre l'application web et le processus isolé.

public record WorkerRequest(ArtifactType Type, byte[] Content, AnalyzerSettings Settings);

/// <summary>Contient soit une analyse, soit un message d'erreur.</summary>
public record WorkerResponse(ArtifactAnalysis? Analysis, string? Error);

/// <summary>Ce que le processus isolé arrive encore à faire. Les deux devraient être faux.</summary>
public record IsolationCheck(bool CanReadFiles, bool CanUseNetwork);
