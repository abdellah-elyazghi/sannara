using Sannara.Eval;

namespace Sannara.Tests;

/// <summary>Le site (dossier docs) doit utiliser exactement les mêmes règles que l'application.</summary>
public class SiteTests
{
    [Fact]
    public void ReglesDuSite_SontAJour()
    {
        string expected = SiteRules.Build(EvalSettings.Load(FindProject()).WatchedDomains);
        string actual = File.ReadAllText(Path.Combine(FindProject(), "docs", "regles.js")).ReplaceLineEndings("\n");

        Assert.True(expected == actual,
            "Les règles ont changé. Lancez : dotnet run --project src/Sannara.Eval -- --site docs/regles.js");
    }

    [Theory]
    [InlineData("style.css")]
    [InlineData("textes.js")]
    [InlineData("pages.js")]
    [InlineData("partage.js")]
    [InlineData("rapport.js")]
    public void Application_UtiliseLesFichiersDuSite(string name)
    {
        string project = FindProject();
        string site = File.ReadAllText(Path.Combine(project, "docs", name)).ReplaceLineEndings("\n");
        string application = File.ReadAllText(Path.Combine(project, "src", "Sannara.Web", "wwwroot", "commun", name)).ReplaceLineEndings("\n");

        Assert.True(site == application, $"Copiez docs/{name} dans src/Sannara.Web/wwwroot/commun.");
    }

    private static string FindProject()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "docs", "regles.js")))
            folder = folder.Parent;
        return folder?.FullName ?? throw new DirectoryNotFoundException("docs/regles.js est introuvable.");
    }
}
