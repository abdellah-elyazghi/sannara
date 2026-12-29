namespace Sannara.Domain;

/// <summary>Fait observé par un analyseur, sans points.</summary>
public record Signal(string Rule, string Evidence);

/// <summary>Signal auquel le moteur a attribué des points.</summary>
public record ScoredSignal(string Rule, int Points, string Evidence);
