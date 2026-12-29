using System.Text.RegularExpressions;

namespace Sannara.Analyzers;

/// <summary>Services où n'importe qui obtient une adresse gratuitement.</summary>
public static partial class HostingList
{
    // Tunnels anonymes et noms jetables : très rares dans un lien envoyé au public.
    private static readonly string[] Disposable =
    [
        "trycloudflare.com", "ngrok.io", "ngrok.app", "ngrok.dev", "ngrok-free.app", "ngrok-free.dev", "loca.lt",
        "serveo.net", "lhr.life", "localhost.run", "pinggy.link",
        "duckdns.org", "ddns.net", "ydns.eu", "hopto.org", "zapto.org", "sytes.net", "myftp.org", "servehttp.com",
        "serveftp.com", "dynv6.net", "freeddns.org", "mooo.com", "co.vu", "serveirc.com",
        "abrdns.com", "ddnss.de", "cloud-ip.cc", "previewship.net", "yourwebs.app",
        "myftp.biz", "cloudns.ph", "cloudns.cc", "dynvpn.de"
    ];

    // Pages gratuites sous un domaine réputé : beaucoup de sites honnêtes aussi.
    private static readonly string[] Free =
    [
        "storage.googleapis.com", "web.app", "firebaseapp.com", "run.app", "appspot.com", "sites.google.com",
        "amazonaws.com", "amplifyapp.com", "blob.core.windows.net", "web.core.windows.net", "azurewebsites.net",
        "github.io", "pages.dev", "workers.dev", "r2.dev", "netlify.app", "vercel.app", "glitch.me", "repl.co", "replit.app",
        "onrender.com", "fly.dev", "surge.sh", "wasmer.app", "bolt.host", "lovable.app", "edgeone.app", "codesandbox.io",
        "weebly.com", "weeblysite.com", "wixsite.com", "filesusr.com", "usrfiles.com", "webflow.io", "framer.app",
        "godaddysites.com", "square.site", "teachable.com", "mystrikingly.com", "yolasite.com", "jimdosite.com", "webcindario.com",
        "000webhostapp.com", "infinityfreeapp.com", "rf.gd", "great-site.net", "byethost6.com", "unaux.com", "hyperphp.com",
        "xsph.ru", "swtest.ru", "selcdn.ru", "myqcloud.com", "appdomain.cloud", "cprapid.com", "plesk.page",
        "wcomhost.com", "mybluehost.me", "hosting-test.net", "temporary.link", "ic0.app", "ipfs.io", "dweb.link", "pagedemo.co",
        "jimdofree.com", "csb.app", "framer.ai", "liveblog365.com", "lovestoblog.com", "atwebpages.com", "webspace.re",
        "craftum.io", "edgeone.dev", "framer.website", "typedream.app", "zapier.app", "4everland.app", "ondigitalocean.app",
        "flazio.online", "teleporthq.app", "shipped.page", "alwaysdata.net", "zya.me", "cloudclusters.net", "gitbook.io"
    ];

    // Hébergeurs et extensions où, dans nos mesures, les pièges dépassent très largement les sites honnêtes.
    private static readonly string[] Abused =
    [
        "vercel.app", "pages.dev", "netlify.app", "godaddysites.com", "craftum.io", "replit.app", "weebly.com", "edgeone.dev",
        "jimdofree.com", "webflow.io", "wasmer.app", "zapier.app", "ondigitalocean.app", "framer.website", "framer.app",
        "teleporthq.app", "lovable.app", "4everland.app", "typedream.app",
        "cfd", "sbs", "click", "ink", "lat", "top", "autos", "vip", "win", "icu", "cyou", "bid", "lol"
    ];

    public static bool IsAbused(string host) => Abused.Any(d => DomainName.IsUnder(host, d));

    /// <summary>Vrai pour le service lui-même : « vercel.app » appartient à tout le monde, pas à un fraudeur.</summary>
    public static bool IsService(string domain) => Free.Contains(domain) || Disposable.Contains(domain);

    public static bool IsDisposable(string host) => Disposable.Any(d => DomainName.IsUnder(host, d));

    public static bool IsFree(string host) => Free.Any(d => DomainName.IsUnder(host, d)) || Blogspot().IsMatch(host);

    [GeneratedRegex(@"(^|\.)blogspot\.[a-z]{2,3}(\.[a-z]{2})?$")]
    private static partial Regex Blogspot();
}
