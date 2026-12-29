// Fichier généré depuis le C#. Ne pas modifier à la main :
// dotnet run --project src/Sannara.Eval -- --site docs/regles.js
globalThis.SANNARA_REGLES = {
  "DomainName.Format": {
    "source": "^([\\p{L}\\p{N}_-]+\\.)+[\\p{L}\\p{N}-]{2,}\\.?$",
    "flags": "u"
  },
  "DomainName.RiskyCountries": [
    "tk",
    "ml",
    "ga",
    "cf",
    "gq",
    "cc",
    "ws",
    "to",
    "me",
    "io",
    "co",
    "tv",
    "su",
    "pw",
    "la",
    "cm"
  ],
  "DomainName.SecondLevel": [
    "ac",
    "co",
    "com",
    "edu",
    "gob",
    "gouv",
    "gov",
    "net",
    "org"
  ],
  "DomainName.SingleAddressBrands": [
    "facebook",
    "instagram",
    "whatsapp",
    "netflix",
    "roblox",
    "steamcommunity",
    "coinbase",
    "metamask",
    "trustwallet"
  ],
  "HostingList.Abused": [
    "vercel.app",
    "pages.dev",
    "netlify.app",
    "godaddysites.com",
    "craftum.io",
    "replit.app",
    "weebly.com",
    "edgeone.dev",
    "jimdofree.com",
    "webflow.io",
    "wasmer.app",
    "zapier.app",
    "ondigitalocean.app",
    "framer.website",
    "framer.app",
    "teleporthq.app",
    "lovable.app",
    "4everland.app",
    "typedream.app",
    "cfd",
    "sbs",
    "click",
    "ink",
    "lat",
    "top",
    "autos",
    "vip",
    "win",
    "icu",
    "cyou",
    "bid",
    "lol"
  ],
  "HostingList.Blogspot": {
    "source": "(^|\\.)blogspot\\.[a-z]{2,3}(\\.[a-z]{2})?$",
    "flags": "u"
  },
  "HostingList.Disposable": [
    "trycloudflare.com",
    "ngrok.io",
    "ngrok.app",
    "ngrok.dev",
    "ngrok-free.app",
    "ngrok-free.dev",
    "loca.lt",
    "serveo.net",
    "lhr.life",
    "localhost.run",
    "pinggy.link",
    "duckdns.org",
    "ddns.net",
    "ydns.eu",
    "hopto.org",
    "zapto.org",
    "sytes.net",
    "myftp.org",
    "servehttp.com",
    "serveftp.com",
    "dynv6.net",
    "freeddns.org",
    "mooo.com",
    "co.vu",
    "serveirc.com",
    "abrdns.com",
    "ddnss.de",
    "cloud-ip.cc",
    "previewship.net",
    "yourwebs.app",
    "myftp.biz",
    "cloudns.ph",
    "cloudns.cc",
    "dynvpn.de"
  ],
  "HostingList.Free": [
    "storage.googleapis.com",
    "web.app",
    "firebaseapp.com",
    "run.app",
    "appspot.com",
    "sites.google.com",
    "amazonaws.com",
    "amplifyapp.com",
    "blob.core.windows.net",
    "web.core.windows.net",
    "azurewebsites.net",
    "github.io",
    "pages.dev",
    "workers.dev",
    "r2.dev",
    "netlify.app",
    "vercel.app",
    "glitch.me",
    "repl.co",
    "replit.app",
    "onrender.com",
    "fly.dev",
    "surge.sh",
    "wasmer.app",
    "bolt.host",
    "lovable.app",
    "edgeone.app",
    "codesandbox.io",
    "weebly.com",
    "weeblysite.com",
    "wixsite.com",
    "filesusr.com",
    "usrfiles.com",
    "webflow.io",
    "framer.app",
    "godaddysites.com",
    "square.site",
    "teachable.com",
    "mystrikingly.com",
    "yolasite.com",
    "jimdosite.com",
    "webcindario.com",
    "000webhostapp.com",
    "infinityfreeapp.com",
    "rf.gd",
    "great-site.net",
    "byethost6.com",
    "unaux.com",
    "hyperphp.com",
    "xsph.ru",
    "swtest.ru",
    "selcdn.ru",
    "myqcloud.com",
    "appdomain.cloud",
    "cprapid.com",
    "plesk.page",
    "wcomhost.com",
    "mybluehost.me",
    "hosting-test.net",
    "temporary.link",
    "ic0.app",
    "ipfs.io",
    "dweb.link",
    "pagedemo.co",
    "jimdofree.com",
    "csb.app",
    "framer.ai",
    "liveblog365.com",
    "lovestoblog.com",
    "atwebpages.com",
    "webspace.re",
    "craftum.io",
    "edgeone.dev",
    "framer.website",
    "typedream.app",
    "zapier.app",
    "4everland.app",
    "ondigitalocean.app",
    "flazio.online",
    "teleporthq.app",
    "shipped.page",
    "alwaysdata.net",
    "zya.me",
    "cloudclusters.net",
    "gitbook.io"
  ],
  "LinkChecker.ShownDomain": {
    "source": "^(https?://)?(?<domain>([\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}-]+\\.)+[a-z]{2,})([/:?#]\\S*)?$",
    "flags": "iu"
  },
  "LinkExtractor.DataImage": {
    "source": "data:image/[a-z+]+;base64,(?<data>[A-Za-z0-9+/=]+)",
    "flags": "iu"
  },
  "LinkExtractor.FileExtensions": [
    "pdf",
    "doc",
    "docx",
    "xls",
    "xlsx",
    "ppt",
    "pptx",
    "zip",
    "html",
    "htm",
    "txt",
    "jpg",
    "png",
    "js"
  ],
  "LinkExtractor.PlainUrl": {
    "source": "https?://[^\\s<>\"]+|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}@./-])(www\\.([\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}-]+\\.)+[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]{2,}(/[^\\s<>\"]*)?|([\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}-]+\\.)+[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]{2,}/[^\\s<>\"]*)",
    "flags": "iu"
  },
  "LinkShapeAnalyzer.BaitWord": {
    "source": "(^|[./_?&=-])(?<word>log-?in|logon|sign-?in|verif(y|ication|ied|ier)?|secur(e|ity|ise)|securis(e|er)|account|update|confirm(ation|er)?|wallet|banking|password|webmail|unlock|suspended|recovery?|billing|support|auth|connexion|compte|colis|livraison|amende|remboursement|otp|kyc|airdrop|claim|pay|payments?|notice|tracking|rewards?|bonus|tolls?|refund)(?=[./_?&=\\p{Nd}-]|$)",
    "flags": "iu"
  },
  "LinkShapeAnalyzer.CheapBait": {
    "source": "(?<word>log-?in|logon|invite|reward|hadiah|pemenang|bonus|giveaway|airdrop|gift|claim|soporte|member|helpdesk|help-?center|document|docu|pdf|e?mail|refund|desktop|suite|extension|extnsion|exten[st]|official|auth|secure|token|usdt|bank|clone|bill|customer|business|meta|unlock|broadband|invoice)",
    "flags": "u"
  },
  "LinkShapeAnalyzer.Consonants": {
    "source": "[bcdfghjklmnpqrstvwxz]{7,}",
    "flags": "u"
  },
  "LinkShapeAnalyzer.CountryPath": {
    "source": "^/[a-z]{2}/?(index\\.(html?|php))?$",
    "flags": "u"
  },
  "LinkShapeAnalyzer.FakeEnding": {
    "source": "[.-](?:com|gov|org|net|gouv)(-[a-z0-9-]+\\.|\\p{Nd}+\\.|\\.[a-z0-9-]{3,}\\.[a-z]{2,}$)|\\.(?:de|fr|uk|es|it|pl|pt|nl|be|ch|ma)-[a-z0-9]+\\.|-(?:com|gov|gouv)\\.",
    "flags": "u"
  },
  "LinkShapeAnalyzer.GluedBait": {
    "source": "(?<word>account|banking|webmail|verif[iy]|recovery|suspend|payment|signin|wallet|confirm|securis|support)",
    "flags": "u"
  },
  "LinkShapeAnalyzer.HackedSite": {
    "source": "/(wp-content|wp-includes|wp-admin/(css|js|images|includes|user|maint)|\\.well-known)/(?!.*\\.(pdf|jpe?g|png|gif|webp|svg|zip|docx?|xlsx?|pptx?|epub|mp[34]|css|js|json|txt)$)",
    "flags": "iu"
  },
  "LinkShapeAnalyzer.HexLabel": {
    "source": "^(?=.*\\p{Nd})(?=.*[a-f])[0-9a-f]{8,}$",
    "flags": "u"
  },
  "LinkShapeAnalyzer.HiddenData": {
    "source": "[A-Za-z0-9+_-]{12,}(=|%3D){1,2}(?=[/?&]|$)|aHR0c[A-Za-z0-9]{8,}|[/?&=][^/?&=\\s]+(@|%40)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}-]+\\.[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]{2,}",
    "flags": "iu"
  },
  "LinkShapeAnalyzer.MixedLabel": {
    "source": "^(?=.{8,})(?=.*[a-z])[a-z-]*\\p{Nd}+[a-z-]+\\p{Nd}+[a-z-]+\\p{Nd}+",
    "flags": "u"
  },
  "LinkShapeAnalyzer.NumberLabel": {
    "source": "^\\p{Nd}{6,}[a-z]{0,3}$",
    "flags": "u"
  },
  "LinkShapeAnalyzer.NumberedPage": {
    "source": "\\p{Nd}{5,}",
    "flags": "u"
  },
  "LookAlike.Homoglyphs": {
    "0": "o",
    "1": "l",
    "i": "l",
    "а": "a",
    "е": "e",
    "о": "o",
    "р": "p",
    "с": "c",
    "х": "x",
    "у": "y",
    "і": "l",
    "ѕ": "s",
    "к": "k",
    "м": "m"
  },
  "SmsLureAnalyzer.BrokenThenNew": {
    "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((cass[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|perdu|vole|broke[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|smash[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lost|damag[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tkhes?ser[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|تكسر[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|انكسر[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|ضاع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*) .{0,80}(nouveau (numero|num)|new number|ra9mi? (l)?jdid|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*رقمي الجديد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
    "flags": "u"
  },
  "SmsLureAnalyzer.GovernmentSites": [
    "gov.ma",
    "gouv.fr",
    "gov",
    "gov.uk",
    "gc.ca",
    "gov.au",
    "gob.es",
    "gov.sa",
    "gov.ae",
    "gov.in"
  ],
  "SmsLureAnalyzer.HasAskCode": {
    "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((envoie|envoyez|envoyer|donne|donnez|renvoie|communique|transmet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|send|give|forward|tell|share|sift[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|sifet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|3tini|gol[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|ارسل|صيفط|سيفط|عطيني|اعطني)[ -].{0,37}(l?code|otp|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*كود[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*رمز[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|(l?code|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*كود[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*رمز[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*) .{0,50}(sift[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|sifet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|3tih|3tini|صيفط[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|سيفط[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|عطيني|ارسله[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
    "flags": "u"
  },
  "SmsLureAnalyzer.HasContact": {
    "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(whats.?app|watsap|telegram|viber|cliqu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|clic|reclame[rz]|mettre a jour imperativement|commandez|click|tap|lien|link|enlace|ci.dessous|below|call|appele[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|rappele[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|contact[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|telephone[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* au|llame|reply|repond[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|jaweb[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|visit|اتصل[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|اضغط[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*رابط[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*واتس[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*للتواصل[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*اتصال[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*زياره[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|يرجي|الرجاء|المرجو|سجل|dkhol|dkhel|klik[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|rendez-vous sur|formulaire|site (internet|web)|suivez|instructions?|(veuillez|please|pls|kindly|merci de|imperativement) .{0,30}(pay[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|regl[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|confirm[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|updat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|verif[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mettre a jour|remplir|renouvel[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|submit|provide|regularis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
    "flags": "u"
  },
  "SmsLureAnalyzer.HasNumber": {
    "source": "[+٠-٩0-9]([ .-]?[٠-٩0-9]){8,13}",
    "flags": "u"
  },
  "SmsLureAnalyzer.HasPhoneTrouble": {
    "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(nouveau (numero|num|portable|telephone|tel)|(change|perdu|casse|vole|abime|cass[ée]e?) .{0,20}(numero|num|telephone|tel|portable|gsm)|(telephone|portable|tel|gsm) .{0,25}(casse|perdu|vole|tombe|abime|panne|hs|marche plus)|(new|temp|temporary|this|spare|other|different) (phone )?(number|num|no|phone|cell)|(broke[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|smash[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lost|crack[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|damag[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|drop[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|stolen|water damage[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*) .{0,25}(phone|mobile|cell)|(phone|mobile|cell|fone)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* .{0,30}(broke[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|smash[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lost|crack[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|damag[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|stolen|work|repair[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|water|die|died|dead)|(friend[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mates?) (phone|mobile)|numero nuevo|nuevo numero|(numero|nmra|nemra|ra9mi?) (l?jdid[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tani[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lakhra?)|(tele[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tilifoun|portable|gsm) .{0,20}(khser[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tkhes?ser[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|therres[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tserre9[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|sre9[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|da3[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mcha[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*رقمي الجديد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|رقم[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* .{0,12}جديد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*(هاتف|تلفون|تيليفون|تليفون|جوال)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* .{0,20}(انكسر|تكسر|ضاع|سرق|تسرق|خسر|تعطل|طاح)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|(انكسر|تكسر|ضاع|سرق|تسرق|خسر|تعطل)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* .{0,15}[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*(هاتف|تلفون|تيليفون|تليفون|جوال)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
    "flags": "u"
  },
  "SmsLureAnalyzer.HasRelative": {
    "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(papa|maman|mamie|papi|papy|(mon|ma) (cher|chere|cheri[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|mum+y?|mom+y?|dad+y?|mam|grandma|grandpa|nan|mama|hijo|hija|baba|walida?|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*ماما[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*امي[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*بابا[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*ابي[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*الوالد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*يما[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|(ton|ta|votre) (fils|fille)|your (son|daughter))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
    "flags": "u"
  },
  "SmsLureAnalyzer.HasSendMoney": {
    "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((envoie|envoyer|envoi|vire|virer|prete|preter|avance|depanne|send|transfer|lend|wire|pay|payer|borrow|sift|sifet|ssift|3tini|sellef[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* .{0,40}(argent|euros?|eur|dh|dhs|dirhams?|mad|€|\\$|£|money|cash|flous|flouss|recharge|\\p{Nd}{2,5})|(ارسل|صيفط|سيفط|حول|سلف)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* .{0,30}(فلوس|مال|مبلغ|درهم|دراهم|\\p{Nd}{2,5})[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|besoin (d'argent|que tu (paies|payes|regles))|(pay|owe) .{0,20}(bill|invoice|debt))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
    "flags": "u"
  },
  "SmsLureAnalyzer.HiddenZero": {
    "source": "([a-z])0([a-z])",
    "flags": "u"
  },
  "SmsLureAnalyzer.KnownContact": {
    "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(au dos de (votre|la) carte|(back|reverse) of (your|the) card|votre (conseiller|agence|banque|medecin)|(en|dans (une|nos|votre)|a l'|passez? (a l'|en ))agences?|(ignore[rz]?|ignorer) (ce|cet|this)|(can|please) ignore|call your bank)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
    "flags": "u"
  },
  "SmsLureAnalyzer.Lures": [
    [
      "SMS_FAKE_FINE",
      "amende ou péage à payer, avec un lien ou un numéro",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((amendes?|infractions?|contraventions?|proces[- ]verbal|exces de vitesse|radar|antai|stationnement|speeding|traffic (ticket|violation|offen[cs]e|fine)|parking (fine|ticket|charge|penalty|violation|invoice)|penalty charge|unpaid (fine|ticket|toll)s?|tolls?|e-?zpass|fastrak|sunpass|linkt|peage|multas?|sancion|peaje|crit'?air|vignette|permis .{0,20}suspendu|mokhalaf[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|moukhalaf[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mukhalaf[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mou?khalfa|ghara?ma|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*مخالف[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*غرام[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*محضر[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(impaye[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|unpaid|outstanding|overdue|en retard|retard|relance|rappel|poursuites?|major[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|dossier|montant|consult[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|due|owed?|balance|penalt[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|avoid|eviter|late fees?|pendiente|pay[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|regl[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|regularis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|acquitt[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|settle[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|pague|pagar|abon[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|khell?es[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*ادفع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*دفع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*سداد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تسديد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*اداء[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*خلص[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*متابع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*مستحق[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|(impaye[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|unpaid|outstanding|overdue|en retard|retard|relance|rappel|poursuites?|major[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|dossier|montant|consult[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|due|owed?|balance|penalt[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|avoid|eviter|late fees?|pendiente|pay[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|regl[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|regularis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|acquitt[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|settle[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|pague|pagar|abon[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|khell?es[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*ادفع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*دفع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*سداد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تسديد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*اداء[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*خلص[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*متابع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*مستحق[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(amendes?|infractions?|contraventions?|proces[- ]verbal|exces de vitesse|radar|antai|stationnement|speeding|traffic (ticket|violation|offen[cs]e|fine)|parking (fine|ticket|charge|penalty|violation|invoice)|penalty charge|unpaid (fine|ticket|toll)s?|tolls?|e-?zpass|fastrak|sunpass|linkt|peage|multas?|sancion|peaje|crit'?air|vignette|permis .{0,20}suspendu|mokhalaf[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|moukhalaf[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mukhalaf[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mou?khalfa|ghara?ma|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*مخالف[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*غرام[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*محضر[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_FAKE_PARCEL",
      "colis à débloquer, avec un lien ou un numéro",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((colis|livraison|acheminement|frais de (port|reprogrammation|livraison|douane)|parcels?|packages?|pkg|deliver[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|re-?deliver[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|shipments?|shipping|courier|envoi|courrier|affranchissement|paquetes?|pedido|envio|entrega|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*طرد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*شحن[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*توصيل[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*كولي[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lcolis|koli[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(frais|fees?|charges?|cost|postage|taxes?|customs|douan[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|aduana[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tasas?|unpaid|attente|pending|suspend[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|suspen[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|bloqu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|interromp[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|echou[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|echec|fail[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|missed|attempted|unable|couldn'?t|could not|not (be )?deliver[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tent[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|essaye|retourn[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|return[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|reten[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|retenu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|held|on hold|stopped|erron[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|incorrect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|incomplet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|wrong|insuffis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|probleme|problem|issue|entrepot|depot|warehouse|arriv[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|erreur|error|await[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|re-?arrang[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|expediteur|waiting|en route|on its way|scheduled?|re-?schedul[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|re-?program[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|reprogramm[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|re-?book|rebook|confirm[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|updat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mise? a jour|mettre a jour|choisi[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|suivez|suivi|track[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|instructions?|recuper[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|collect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|not home|absen[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|pay[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|regl[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|regularis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|acquitt[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|settle[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|pague|pagar|abon[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|khell?es[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*ادفع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*دفع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*سداد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تسديد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*اداء[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*خلص[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*رسوم[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*جمارك[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*عنوان[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تعذر[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*معلق[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|7bess?|m7bouss?)|(frais|fees?|charges?|cost|postage|taxes?|customs|douan[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|aduana[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tasas?|unpaid|attente|pending|suspend[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|suspen[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|bloqu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|interromp[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|echou[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|echec|fail[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|missed|attempted|unable|couldn'?t|could not|not (be )?deliver[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tent[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|essaye|retourn[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|return[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|reten[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|retenu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|held|on hold|stopped|erron[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|incorrect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|incomplet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|wrong|insuffis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|probleme|problem|issue|entrepot|depot|warehouse|arriv[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|erreur|error|await[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|re-?arrang[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|expediteur|waiting|en route|on its way|scheduled?|re-?schedul[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|re-?program[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|reprogramm[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|re-?book|rebook|confirm[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|updat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mise? a jour|mettre a jour|choisi[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|suivez|suivi|track[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|instructions?|recuper[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|collect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|not home|absen[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|pay[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|regl[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|regularis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|acquitt[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|settle[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|pague|pagar|abon[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|khell?es[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*ادفع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*دفع[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*سداد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تسديد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*اداء[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*خلص[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*رسوم[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*جمارك[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*عنوان[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تعذر[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*معلق[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|7bess?|m7bouss?)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(colis|livraison|acheminement|frais de (port|reprogrammation|livraison|douane)|parcels?|packages?|pkg|deliver[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|re-?deliver[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|shipments?|shipping|courier|envoi|courrier|affranchissement|paquetes?|pedido|envio|entrega|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*طرد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*شحن[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*توصيل[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*كولي[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lcolis|koli[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_FAKE_PARCEL",
      "livraison manquée, avec un lien ou un numéro",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(((missed|tried) (you|to deliver)|no ?one was (available|home))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(deliver[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|redeliver[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|re-?arrange|re-?schedule|slot|visit)|(deliver[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|redeliver[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|re-?arrange|re-?schedule|slot|visit)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((missed|tried) (you|to deliver)|no ?one was (available|home)))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_FAKE_PRIZE",
      "cadeau ou gain à récupérer, avec un lien ou un numéro",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((vous avez|tu as|avez) (ete )?(gagne|remporte|selectionne|choisi|tire au sort|recompense)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|(ete|etes) (l'heureux )?(gagnant|selectionne|recompense|tire au sort)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|vous (est|sont) (reserve|offert)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|(you|number|no|email|mobile|mob|sim)\\.? ?(have|has|'ve|ve|are|was|were|is|just)? ?(been |a |the )?(won|win|winner|selected|awarded|chosen)|(have|has) (been )?(awarded|won|selected)|(claim|collect|redeem|reclame[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|recuper[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|recever[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*) (your|you|ur|the|now|votre|le|la|vos|a|my)? ?(free |exclusive |special )?(prize|gift|reward[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|bonus|points|cadeau|prix|lot|recompense|gain|cheque|voucher|package|win[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|(your|votre|ur) (free |exclusive |special )?(prize|gift|reward|cadeau|recompense|lot)|reward points?|lucky (draw|winner)|lottery|loterie|jackpot|(ha|has) (sido )?(ganado|seleccionad[oa])|premio|rbe?7ti?[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|rbahti?[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|offre \\p{Nd}+ [\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+ (gratuit|offert)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|(vous )?offre .{0,25}gratuit[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|(obtenez|recevez) .{0,20}gratuit[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|(get|claim) (your |a |the )?free|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*ربحت[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*فزت[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*جائز[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*جايز[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*هديتك[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|هديه[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* .{0,20}(بانتظارك|تنتظرك)|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*مجانيه .{0,30}(للمطالبه|اضغط)|(numero|abonnement|forfait|iphone|samsung|smartphone) .{0,25}(gratuit|offert|reserve)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_ACCOUNT_THREAT",
      "compte ou carte présenté comme bloqué",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((comptes?|accounts?|accts?|acct|a/c|cartes?|cards?|cuentas?|tarjetas?|atm|online|banking|access|acces|acceso|abonnement|subscription|membership|suscripcion|ligne|sim|esim|wallet|kyc|yono|netbanking|paypal|netflix|amazon|apple ?id|icloud|electricity|power|profile?|service|documents?|pytm|pyt.?m|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*حساب[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*بطاق[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lcompte[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lkart[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(suspen[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|bloqu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|block[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lock[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|restrict[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|restreint[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|restric[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|limit(e|ee|ado|ada)|(been|is|temporarily|are) limited|desactiv[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|deactivat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|disabl[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|clotur[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|closed|terminat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|expir[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|revoked|cancel[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|annul[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|on hold|deconnect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|disconnect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|bloka[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tbloka[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mbloqu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*محظور[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*حظر[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*ايقاف[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*اغلاق[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تجميد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*موقوف[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*توقيف[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*بلوك[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|(suspen[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|bloqu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|block[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lock[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|restrict[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|restreint[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|restric[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|limit(e|ee|ado|ada)|(been|is|temporarily|are) limited|desactiv[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|deactivat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|disabl[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|clotur[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|closed|terminat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|expir[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|revoked|cancel[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|annul[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|on hold|deconnect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|disconnect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|bloka[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|tbloka[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mbloqu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*محظور[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*حظر[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*ايقاف[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*اغلاق[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تجميد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*موقوف[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*توقيف[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*بلوك[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(comptes?|accounts?|accts?|acct|a/c|cartes?|cards?|cuentas?|tarjetas?|atm|online|banking|access|acces|acceso|abonnement|subscription|membership|suscripcion|ligne|sim|esim|wallet|kyc|yono|netbanking|paypal|netflix|amazon|apple ?id|icloud|electricity|power|profile?|service|documents?|pytm|pyt.?m|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*حساب[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*بطاق[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lcompte[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|lkart[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_ACCOUNT_THREAT",
      "activité inconnue annoncée pour faire réagir vite",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((suspicious|unusual|unrecogni[sz]ed|irregular|unauthori[sz]ed|unknown|new location|suspecte?s?|suspicieu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|inhabituell?e?s?|inconnue?|sospechos[oa]|no reconocid[oa]) .{0,25}(activit[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|actividad|transaction[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|transaccion[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|log.?in[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|sign.?in[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|connexion|payee|device|appareil|dispositivo|payment|paiement|ip|acces[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|attempts?|charge|cargo|retrait|beneficiary|inicio)|(new|nouvel(le)?|nuevo) .{0,12}(payee|device|log.?in|sign.?in|appareil|connexion|beneficiaire|dispositivo)|(retrait|esim|e-sim|transaction|activation) .{0,20}(a ete|est) (demande|commande)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|demande d'activation|(payee|login|log-in|device|payment|transaction|transfer|charge) .{0,60}(was not you|wasn'?t you|not you|if this was|if not|was added|unauthori[sz]ed|attempt[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|detected|on hold)|connexions? (suspect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|suspicieu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|inhabituel[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|didn'?t (authenticate|authori[sz]e|make|request)|(lost |your )(iphone|device|phone).{0,20}(located|found)|(n'est|n'etes) pas (vous|a l'origine)|si (ce n'est|il ne s'agit) pas (de )?vous|si no (has sido|fue|eres|ha sido|reconoce)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_DATA_REQUEST",
      "demande de mettre à jour ou de confirmer des informations",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((mettre a jour|mettez a jour|mise a jour|actualis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|confirm[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|verif[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|valid[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|identifi[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|renseignez (vos|votre)|remplir|remplissez|saisi[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|complet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|incomplet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|incorrect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|updat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|re-?activ[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|restor[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|unlock[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|deblo[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|regularis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|retabl[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|renouvel[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|renew[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|submit|provide|secure|link|actuali[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|active|activa[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|activer|authentif[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|manqu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تحديث[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تاكيد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تنشيط[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تفعيل[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|akked[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(informations?|infos?|coordonnees|donnees|identite|identity|details?|data|datos|informacion|password|mot de passe|pan|kyc|aadhar|bvn|ssn|carte (vitale|vitale?|bancaire|bleue)|compte|account|acct|cuenta|adresse|address|formulaire|form|identifiants?|espace client|dossier|securite|pass (securite|digital|cyberplus)|trusted (user|device)|copie de votre (cin|carte|piece|passeport)|mode de paiement|mobile (no|number)|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*بيانات[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*معلومات[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*حساب[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*بطاق[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|m3loumat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|ma3loumat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|(informations?|infos?|coordonnees|donnees|identite|identity|details?|data|datos|informacion|password|mot de passe|pan|kyc|aadhar|bvn|ssn|carte (vitale|vitale?|bancaire|bleue)|compte|account|acct|cuenta|adresse|address|formulaire|form|identifiants?|espace client|dossier|securite|pass (securite|digital|cyberplus)|trusted (user|device)|copie de votre (cin|carte|piece|passeport)|mode de paiement|mobile (no|number)|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*بيانات[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*معلومات[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*حساب[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*بطاق[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|m3loumat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|ma3loumat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(mettre a jour|mettez a jour|mise a jour|actualis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|confirm[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|verif[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|valid[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|identifi[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|renseignez (vos|votre)|remplir|remplissez|saisi[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|complet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|incomplet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|incorrect[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|updat[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|re-?activ[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|restor[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|unlock[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|deblo[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|regularis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|retabl[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|renouvel[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|renew[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|submit|provide|secure|link|actuali[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|active|activa[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|activer|authentif[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|manqu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تحديث[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تاكيد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تنشيط[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تفعيل[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|akked[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_DATA_REQUEST",
      "carte Vitale à commander ou à renouveler par message",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((carte vi?tale)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(expir[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|disponible|commande[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|renouvel[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mettre a jour|mise a jour)|(expir[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|disponible|commande[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|renouvel[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|mettre a jour|mise a jour)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(carte vi?tale))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_DATA_REQUEST",
      "renouvellement demandé par un lien",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((renouvel[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|renew[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(echeance|obligatoire|expir[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|required|nom de domaine|domain)|(echeance|obligatoire|expir[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|required|nom de domaine|domain)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(renouvel[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|renew[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_EASY_MONEY",
      "remboursement ou aide à réclamer par un lien",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(rembours[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|indemnis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|refund[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|rebates?|overcharged|reembolso|devolucion|surfactur[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|debitee? (a )?(2|deux) (fois|reprises)|cheque energie|prime|aides? (de l'etat|a la|exceptionnelle|financiere)|(eligible|admissible) a |aide .{0,30}\\p{Nd}+([.,]\\p{Nd}+)? ?(€|euros?|dh)|(reclam[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|convertir) .{0,20}(formation|solde|budget)|(funds?|payment|money|deposit) .{0,25}(sent to you|to you due|waiting for you)|sends? you (funds?|money)|cpf|c\\.? ?p\\.? ?f|(formation|droits) .{0,30}(gratuit[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|financee?|prise en charge|expir[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|active[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|allocation|stimulus|grants?|relief fund|compensation|tax return|trop.percu|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*استرداد[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*تعويض[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*دعم مالي[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|da3m)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_EASY_MONEY",
      "argent facile, emploi ou prêt proposé par un inconnu",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((earn|gagne[rz]|gana[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*) .{0,30}(\\p{Nd}{2,} ?(dh|dhs|mad|€|euros?|\\$|rs)|money|argent|dinero|daily|day|jour|dia|week|semaine)|make money|(part|full)[- ]time|work (from|at) home|job (offer|vacanc[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|online job|offre d'emploi|teletravail|travail a domicile|travaill[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+ (a domicile|depuis|chez vous)|recrut[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+ .{0,40}(salaire|par jour|\\p{Nd}{2,})|(daily|monthly) (salary|income|wage)|salaire|investi(r|ssez|ssement)|invest(ment|ing)?|trading|crypto|bitcoin|usdt|(loan|credit|pret|prestamo)s? .{0,40}(approv[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|instant|quick|cash|accept[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|aprobad[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|(approv[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|instant|quick|personal|pre-?approved) .{0,20}(loan|cash|credit)|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*استثمار[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*(دخل|راتب) اضافي[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|(million|billion)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* .{0,60}(transfer|charity|business|fund[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|partner)|inheritance|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*قرض[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*وظيف[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|khedma .{0,20}(dar|online))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "SMS_UNPAID_BILL",
      "facture ou paiement à régulariser",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((facture|invoice|bill|echeance|dette|debt|outstanding|unpaid|impaye[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|overdue|(payment|paiement|prelevement|debit|direct debit|pago|cobro)|montant de)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(impaye[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|unpaid|overdue|outstanding|en retard|retard de|reste a payer|en attente|fail[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|declin[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|refus[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|reject[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|rejet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|unable|unsuccessful|couldn'?t|could not|not (been )?(paid|processed|received|updated?)|(wasn'?t|was not) [\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|echou[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|pendiente|regularis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|defaillance|erreur|processed|updated? your|update)|(impaye[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|unpaid|overdue|outstanding|en retard|retard de|reste a payer|en attente|fail[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|declin[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|refus[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|reject[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|rejet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|unable|unsuccessful|couldn'?t|could not|not (been )?(paid|processed|received|updated?)|(wasn'?t|was not) [\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|echou[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|pendiente|regularis[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|defaillance|erreur|processed|updated? your|update)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])).{0,60}(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(facture|invoice|bill|echeance|dette|debt|outstanding|unpaid|impaye[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|overdue|(payment|paiement|prelevement|debit|direct debit|pago|cobro)|montant de))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ]
  ],
  "SmsLureAnalyzer.NeverShare": {
    "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((ne|jamais|pas|not|never|don'?t|no) .{0,25}(partag[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|communiqu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|divulgu[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|transmet[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|donne[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|envoye[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|shar[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|disclos[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|giv[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|send|compart[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*مشارك[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|l?wi-?fi|[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*واي ?فاي[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|immeuble|portail|porte|door|gate|mat(3tich|siftch|3tiwch)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
    "flags": "u"
  },
  "TextHeuristicsAnalyzer.Families": [
    [
      "urgence",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(urgent(e|es|s)?|immediatement|sans delai|derniere chance|dernier rappel|(sous|dans les|d'ici) (24|48|72) ?h(eures)?|expire(ra)? (aujourd'hui|bientot|dans|le)|a expire|immediately|(within|in) (the next )?(12|24|48|72) ?h(ou)?rs?|(final|last) (notice|warning|reminder|chance|attempt)|(expires?|expiring) (today|soon|in|on)|(has|have|is|are|about to) expired?|act (now|fast)|action (is )?(required|needed)|as soon as possible|time.sensitive|important (notice|update|security)|urgentemente|ultimo aviso|(en|em) 24 horas|expira (hoy|hoje|em|en)|acao necessaria|dringend|sofort|letzte (mahnung|erinnerung|chance)|innerhalb von (24|48) stunden|lauft ab|abgelaufen)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "menace",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(compte.{0,30}(suspendu|bloque|ferme|desactive|limite|restreint)|(suspension|fermeture|blocage) de votre compte|poursuites? judiciaires?|(activite|connexion) (suspecte|inhabituelle)|acces non autorise|paiement (refuse|echoue)|(account|wallet|access|mailbox|subscription|payment|card|service).{0,30}(suspended|locked|closed|disabled|limited|terminated|restricted|deactivated|declined|cancell?ed|blocked|on hold)|legal action|(suspicious|unusual|unrecognized) (activity|sign.?in|log.?in|signin activity)|unauthori[sz]ed (access|transaction|login)|(new device|just logged into) .{0,30}(account|sign)|data breach|avoid (suspension|interruption|losing)|(could not|unable to|failed to) (process|deliver)|(conta|cuenta|cartao|tarjeta).{0,30}(suspens[ao]|suspendida|bloquead[ao]|cancelad[ao])|atividade suspeita|actividad sospechosa|(intimacao|notificacao) judicial|(encomenda|paquete|pedido).{0,40}(retid[ao]|devolvid[ao]|retenido|taxad[ao])|konto.{0,30}(gesperrt|eingeschrankt|deaktiviert)|verdachtige aktivitat)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "demande sensible",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))((confirm|verifi|valid|mett|saisi|actualis)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* (a jour )?(vos|votre) (identifiants?|mot de passe|coordonnees|informations|compte|identite|carte|paiement|abonnement)|code (de verification|de securite|recu par sms)|carte bancaire|virement|frais de (livraison|douane|port)|(confirm|verify|update|validate|restore|review|secure|unlock|reactivate|activate) (your|the) (account|password|identity|information|payment|billing|wallet|email|e-mail|details|mailbox|activity|subscription|address)|(sign|log) in to (your|continue|verify|review|confirm)|gift cards?|wire transfer|bank details|(seed|recovery|secret) phrase|connect your wallet|(confirme|verifique|atualize|actualice|regularize) (seus|sua|seu|su|sus) [\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+|pague (as|a) taxas?|via pix|pagamento via|(bestatigen|aktualisieren|uberprufen|verifizieren) sie (ihre?n?|die))(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ],
    [
      "gain",
      {
        "source": "(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))(vous avez (gagne|ete (selectionne|choisi))|felicitations|(reclam|recuper)ez (votre|vos)|cadeau (gratuit|offert)|bon d'achat|(you have|you've|you) (won|been (selected|chosen))|claim (your|now|my|the)|(exclusive|free|special|loyalty|cash) (reward|gift|bonus|prize)s?|congratulations|airdrop|free spins|(answer|complete|take) (our|a|the|this) (short |quick |brief )?survey|your (reward|prize|winnings|inheritance|bonus)|voce (ganhou|foi (selecionado|sorteado))|(resgat|reclam)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]+ (seus?|suas?|su|tu)|parabens|pontos (acumulados|expira[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]*|livelo)|ha ganado|has ganado|felicidades|sie haben gewonnen|herzlichen gluckwunsch|(kostenlos|gratis)[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]* (geschenk|testen|sichern|freispiele)|freispiele|gewinnen sie|gewinner)(?:(?<=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])|(?<![\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}])(?=[\\p{L}\\p{Mn}\\p{Nd}\\p{Pc}]))",
        "flags": "u"
      }
    ]
  ],
  "UrlAnalyzer.RiskyExtensions": [
    "tk",
    "ml",
    "ga",
    "cf",
    "gq",
    "top",
    "xyz",
    "icu",
    "click",
    "shop",
    "online",
    "site",
    "live",
    "club",
    "buzz",
    "cfd",
    "sbs",
    "rest",
    "beauty",
    "bond",
    "monster",
    "quest",
    "cyou",
    "vip",
    "xin",
    "qpon",
    "life",
    "cc",
    "win",
    "bid",
    "ink",
    "lat",
    "autos",
    "hair",
    "skin",
    "makeup",
    "boats",
    "homes",
    "mom",
    "lol",
    "sa.com",
    "ru.com",
    "za.com",
    "co.com",
    "my.id"
  ],
  "UrlAnalyzer.Shorteners": [
    "bit.ly",
    "tinyurl.com",
    "t.co",
    "is.gd",
    "cutt.ly",
    "rb.gy",
    "ow.ly",
    "short.gy"
  ],
  "WatchedDomains": [
    "acme-bank.example",
    "paypal.com",
    "microsoft.com",
    "microsoftonline.com",
    "outlook.com",
    "office.com",
    "google.com",
    "google.dev",
    "youtube.com",
    "apple.com",
    "icloud.com",
    "amazon.com",
    "netflix.com",
    "spotify.com",
    "disneyplus.com",
    "adobe.com",
    "docusign.net",
    "docusign.com",
    "facebook.com",
    "facebookmail.com",
    "instagram.com",
    "whatsapp.com",
    "linkedin.com",
    "tiktok.com",
    "telegram.org",
    "dhl.com",
    "fedex.com",
    "chronopost.fr",
    "colissimo.fr",
    "laposte.fr",
    "mondialrelay.fr",
    "correios.com.br",
    "poste.ma",
    "attijariwafabank.com",
    "cihbank.ma",
    "bankofafrica.ma",
    "bnpparibas.com",
    "societegenerale.fr",
    "credit-agricole.fr",
    "creditmutuel.fr",
    "labanquepostale.fr",
    "bradesco.com.br",
    "santander.com",
    "mastercard.com",
    "americanexpress.com",
    "ledger.com",
    "metamask.io",
    "trustwallet.com",
    "coinbase.com",
    "binance.com",
    "kraken.com",
    "opensea.io",
    "trezor.io",
    "uniswap.org",
    "tokenpocket.pro",
    "roblox.com",
    "steamcommunity.com",
    "steampowered.com",
    "discord.com",
    "dropbox.com",
    "wetransfer.com",
    "yahoo.com",
    "hotmail.com",
    "usps.com",
    "royalmail.com",
    "swisspost.ch",
    "navyfederal.org",
    "wellsfargo.com",
    "bankofamerica.com",
    "citibank.com",
    "hsbc.com",
    "barclays.co.uk",
    "scotiabank.com",
    "bet365.com",
    "xfinity.com",
    "comcast.net",
    "telstra.com",
    "auspost.com.au",
    "exodus.com",
    "bitmart.com",
    "kucoin.com",
    "robinhood.com",
    "shopee.com",
    "mcafee.com",
    "norton.com",
    "ebay.com",
    "walmart.com",
    "costco.com",
    "telekom.com",
    "ameli.fr"
  ],
  "Weights": {
    "AUTH_DMARC_FAIL": {
      "Email": 30
    },
    "AUTH_MISSING": {
      "Email": 30
    },
    "DMARC_ABSENT": {
      "Email": 20
    },
    "SENDER_INVALID": {
      "Email": 30
    },
    "SENDER_IMPERSONATION": {
      "Email": 35
    },
    "TEXT_OBFUSCATION": {
      "Email": 20
    },
    "REPLY_PATH_MISMATCH": {
      "Email": 10
    },
    "DOMAIN_RECENT_AGE": {
      "Email": 25,
      "Sms": 30,
      "Url": 35,
      "Document": 25
    },
    "URL_TYPOSQUATTING": {
      "Email": 20,
      "Sms": 35,
      "Url": 40,
      "Document": 25
    },
    "URL_HOMOGLYPH": {
      "Email": 35,
      "Sms": 45,
      "Url": 60,
      "Document": 40
    },
    "URL_SUSPICIOUS_FORM": {
      "Email": 10,
      "Sms": 20,
      "Url": 30,
      "Document": 15
    },
    "URL_FREE_HOSTING": {
      "Email": 15,
      "Sms": 20,
      "Url": 20,
      "Document": 15
    },
    "URL_DISPOSABLE_HOST": {
      "Email": 30,
      "Sms": 45,
      "Url": 45,
      "Document": 30
    },
    "URL_ABUSED_HOST": {
      "Sms": 10,
      "Url": 10
    },
    "DOMAIN_REPORTED": {
      "Email": 40,
      "Sms": 60,
      "Url": 70,
      "Document": 45
    },
    "URL_FAKE_ENDING": {
      "Sms": 40,
      "Url": 40
    },
    "URL_RANDOM_NAME": {
      "Sms": 30,
      "Url": 30
    },
    "URL_HACKED_SITE": {
      "Sms": 30,
      "Url": 30
    },
    "URL_HIDDEN_DATA": {
      "Sms": 20,
      "Url": 20
    },
    "URL_BAIT_WORD": {
      "Sms": 15,
      "Url": 15
    },
    "URL_BRAND_IN_PATH": {
      "Sms": 15,
      "Url": 15
    },
    "URL_COUNTRY_PATH": {
      "Sms": 10,
      "Url": 10
    },
    "URL_LONG_NAME": {
      "Sms": 10,
      "Url": 10
    },
    "DOMAIN_RISKY_TLD": {
      "Email": 10,
      "Sms": 20,
      "Url": 20,
      "Document": 10
    },
    "LINK_TEXT_MISMATCH": {
      "Email": 15,
      "Document": 20
    },
    "TEXT_URGENCY_COERCION": {
      "Email": 15,
      "Sms": 25,
      "Document": 15
    },
    "SMS_FAKE_RELATIVE": {
      "Sms": 55
    },
    "SMS_FAKE_FINE": {
      "Sms": 55
    },
    "SMS_FAKE_PRIZE": {
      "Sms": 45
    },
    "SMS_FAKE_PARCEL": {
      "Sms": 35
    },
    "SMS_ACCOUNT_THREAT": {
      "Sms": 40
    },
    "SMS_DATA_REQUEST": {
      "Sms": 35
    },
    "SMS_UNPAID_BILL": {
      "Sms": 35
    },
    "SMS_EASY_MONEY": {
      "Sms": 35
    },
    "SMS_MONEY_REQUEST": {
      "Sms": 20
    },
    "QR_CODE_LINK": {
      "Email": 20,
      "Document": 15
    },
    "ARCHIVE_LOCKED": {
      "Email": 15,
      "Document": 15
    },
    "IMAGE_ONLY": {
      "Email": 15
    },
    "RECIPIENTS_HIDDEN": {
      "Email": 15
    },
    "SENDER_DECORATED": {
      "Email": 10
    },
    "SUBJECT_MONEY": {
      "Email": 10
    },
    "SUBJECT_PRESSURE": {
      "Email": 10
    },
    "DOC_ACTIVE_CONTENT": {
      "Email": 15,
      "Document": 35
    },
    "TRUSTED_SENDER": {
      "Email": -15
    }
  }
};
