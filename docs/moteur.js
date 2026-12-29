// Moteur d'analyse des liens et des SMS. Il tourne dans le navigateur et n'envoie rien sur Internet.
// Les règles viennent de regles.js, exporté depuis le C#. Le test « SiteTests » vérifie que les deux sont à jour.
(function () {
  'use strict';

  const MAX = 5000;
  const cache = new Map();

  function rule(name) {
    const value = globalThis.SANNARA_REGLES[name];
    if (value === undefined) throw new Error('Règle absente : ' + name);
    return value;
  }

  function regex(name) {
    if (!cache.has(name)) cache.set(name, compile(rule(name)));
    return cache.get(name);
  }

  const compile = (r) => new RegExp(r.source, r.flags);

  // ---------- Noms de domaine ----------

  const isUnder = (host, domain) => host === domain || host.endsWith('.' + domain);

  function mainDomain(host) {
    const parts = host.trim().replace(/\.+$/, '').toLowerCase().split('.');
    const two = parts.length >= 3 && parts.at(-1).length === 2 && rule('DomainName.SecondLevel').includes(parts.at(-2));
    return parts.slice(two ? -3 : -2).join('.');
  }

  function isNationalVersion(host, official) {
    const main = mainDomain(host).split('.');
    return main[0] === mainDomain(official).split('.')[0]
      && !rule('DomainName.SingleAddressBrands').includes(main[0])
      && main.at(-1).length === 2
      && !rule('DomainName.RiskyCountries').includes(main.at(-1));
  }

  const isOfficial = (host) => rule('WatchedDomains').some((d) => isUnder(host, d) || isNationalVersion(host, d));
  const isDisposable = (host) => rule('HostingList.Disposable').some((d) => isUnder(host, d));
  const isFree = (host) => rule('HostingList.Free').some((d) => isUnder(host, d)) || regex('HostingList.Blogspot').test(host);
  const riskyEnding = (host) => rule('UrlAnalyzer.RiskyExtensions').find((e) => host.endsWith('.' + e));
  const isIp = (host) => /^\d+\.\d+\.\d+\.\d+$/.test(host) || host.startsWith('[');

  // « xn--... » vers les vraies lettres (RFC 3492).
  function toUnicode(host) {
    return host.split('.').map((label) => {
      if (!label.startsWith('xn--')) return label;
      try { return punycode(label.slice(4)); } catch { return label; }
    }).join('.');
  }

  function punycode(input) {
    const cut = input.lastIndexOf('-');
    const out = cut > 0 ? [...input.slice(0, cut)].map((c) => c.codePointAt(0)) : [];
    let n = 128, i = 0, bias = 72;
    for (let at = cut > 0 ? cut + 1 : 0; at < input.length;) {
      const start = i;
      for (let w = 1, k = 36; ; k += 36) {
        const c = input.charCodeAt(at++);
        const digit = c >= 48 && c <= 57 ? c - 22 : c >= 97 && c <= 122 ? c - 97 : NaN;
        if (Number.isNaN(digit)) throw new RangeError('punycode');
        i += digit * w;
        const t = k <= bias ? 1 : k >= bias + 26 ? 26 : k - bias;
        if (digit < t) break;
        w *= 36 - t;
      }
      const size = out.length + 1;
      let delta = start === 0 ? Math.floor((i - start) / 700) : (i - start) >> 1;
      delta += Math.floor(delta / size);
      let k = 0;
      for (; delta > 455; k += 36) delta = Math.floor(delta / 35);
      bias = k + Math.floor(36 * delta / (delta + 38));
      n += Math.floor(i / size);
      i %= size;
      out.splice(i++, 0, n);
    }
    return String.fromCodePoint(...out);
  }

  // ---------- Noms qui se ressemblent ----------

  function lookAlike(text) {
    const map = rule('LookAlike.Homoglyphs');
    return [...text.toLowerCase().normalize('NFD')].filter((c) => !/\p{Mn}/u.test(c)).map((c) => map[c] ?? c).join('')
      .replaceAll('rn', 'm').replaceAll('vv', 'w');
  }

  const hasForeignLetters = (text) => [...text].some((c) => c.charCodeAt(0) > 127 && rule('LookAlike.Homoglyphs')[c]);

  function distance(a, b) {
    let previous = Array.from({ length: b.length + 1 }, (_, i) => i);
    for (let i = 1; i <= a.length; i++) {
      const current = [i];
      for (let j = 1; j <= b.length; j++)
        current[j] = Math.min(current[j - 1] + 1, previous[j] + 1, previous[j - 1] + (a[i - 1] === b[j - 1] ? 0 : 1));
      previous = current;
    }
    return previous[b.length];
  }

  // Consonnes du nom, sans répétition : « ledgr » et « ledger » donnent « ldgr ».
  const skeleton = (text) => text.replace(/[aeiouy0]/g, '').replace(/(.)\1+/gu, '$1');

  function imitates(label, brand, cheap) {
    if (label === 'cloud' || label === 'amazonaws') return false;
    const a = lookAlike(label), b = lookAlike(brand);
    if (`-${a}-`.includes(`-${b}-`)) return true;
    if (cheap && b.length >= 6 && a.includes(b)) return true;
    const bones = skeleton(brand);
    if (cheap && bones.length >= 4 && label.split('-').some((word) => skeleton(word) === bones)) return true;
    return b.length >= 6 && distance(a, b) === 1;
  }

  // ---------- Liens ----------

  function parseUrl(text) {
    text = text.trim();
    if (!text.includes('://')) text = 'http://' + text;
    let url;
    try { url = new URL(text); } catch { return null; }
    return /^https?:$/.test(url.protocol) && url.hostname ? url : null;
  }

  // Chaque preuve : le code de la règle, une valeur à citer et le morceau à souligner dans le lien.
  function checkUrl(url) {
    const found = [];
    const add = (rule, value, mark) => found.push({ rule, value, mark: mark ?? value });
    const host = url.hostname.toLowerCase(), clean = host.replace(/\.$/, '');
    const ip = isIp(host);

    if (ip) add('URL_SUSPICIOUS_FORM', 'ip', host);
    else if (url.username || url.password) add('URL_SUSPICIOUS_FORM', 'arobase', host);
    else if (rule('UrlAnalyzer.Shorteners').includes(host)) add('URL_SUSPICIOUS_FORM', 'raccourci', host);

    if (isDisposable(host)) add('URL_DISPOSABLE_HOST', host);
    else if (isFree(host)) add('URL_FREE_HOSTING', host);

    const ending = riskyEnding(host);
    if (ending) add('DOMAIN_RISKY_TLD', '.' + ending);

    if (!ip && !isOfficial(clean)) {
      const labels = toUnicode(clean).split('.').slice(0, -1);
      const cheap = isFree(clean) || isDisposable(clean) || Boolean(riskyEnding(clean));
      for (const domain of rule('WatchedDomains')) {
        const label = labels.find((l) => imitates(l, domain.split('.')[0], cheap));
        if (label === undefined) continue;
        add(hasForeignLetters(label) ? 'URL_HOMOGLYPH' : 'URL_TYPOSQUATTING', domain, label);
        break;
      }
    }

    if (!isOfficial(clean)) checkShape(url, clean, ip, add);
    return found;
  }

  function checkShape(url, host, ip, add) {
    const path = url.pathname + url.search;
    const match = (name, text) => regex('LinkShapeAnalyzer.' + name).exec(text);

    const hidden = match('HiddenData', path);
    if (hidden) add('URL_HIDDEN_DATA', '', hidden[0]);

    const hacked = match('HackedSite', url.pathname);
    if (hacked) add('URL_HACKED_SITE', '', hacked[0]);

    const words = url.pathname.toLowerCase().split(/[/\-_.]/);
    const brand = rule('WatchedDomains').map((d) => d.split('.')[0]).find((b) => b.length >= 4 && words.includes(b));
    if (brand) add('URL_BRAND_IN_PATH', brand);

    if (match('CountryPath', url.pathname)) add('URL_COUNTRY_PATH', url.pathname);

    const bait = (m) => add('URL_BAIT_WORD', m.groups.word);
    if (ip) {
      const inPath = match('BaitWord', path);
      if (inPath) bait(inPath);
      return;
    }

    if (match('FakeEnding', host)) add('URL_FAKE_ENDING', mainDomain(host));

    if (rule('HostingList.Abused').some((d) => isUnder(host, d))) add('URL_ABUSED_HOST', host);

    const cheap = isFree(host) || isDisposable(host) || Boolean(riskyEnding(host));
    const random = host.split('.').find((l) => (!l.startsWith('xn--')
      && ['MixedLabel', 'HexLabel', 'NumberLabel', 'Consonants'].some((name) => match(name, l))) || (cheap && match('NumberedPage', l)));
    if (random) add('URL_RANDOM_NAME', random);

    if (host.split('-').length > 3 || host.split('.').length >= 5) add('URL_LONG_NAME', host);

    const word = match('BaitWord', host + path) ?? match('GluedBait', host) ?? (cheap ? match('CheapBait', host) : null);
    if (word) bait(word);
  }

  // ---------- Textes ----------

  // Même texte sans accents, sans majuscules ni caractères invisibles, avec la position d'origine de chaque lettre.
  function normalize(text) {
    let out = '';
    const from = [];
    let space = false, at = 0;
    for (const symbol of text) {
      const start = at;
      at += symbol.length;
      for (const c of symbol.normalize('NFKC').toLowerCase().normalize('NFD')) {
        if (c.length > 1 || /[\p{Cf}\p{Mn}]/u.test(c)) continue;
        const isSpace = /\s|\u0085/.test(c);
        if (!(isSpace && space)) { out += isSpace ? ' ' : c === '’' ? "'" : c; from.push(start); }
        space = isSpace;
      }
    }
    from.push(text.length);
    return { text: out, from };
  }

  function findLinks(text) {
    const pattern = new RegExp(rule('LinkExtractor.PlainUrl').source, 'giu');
    const seen = new Set(), links = [];
    for (const m of text.matchAll(pattern)) {
      const shown = m[0].replace(/[.,;:!?)»"']+$/, '');
      const target = /^https?:\/\//i.test(shown) ? shown : 'http://' + shown;
      if (seen.has(target)) continue;
      seen.add(target);
      links.push({ shown, target, start: m.index, url: parseUrl(target) });
    }
    return links;
  }

  const range = (n, m) => [n.from[m.index], n.from[m.index + m[0].length - 1] + 1];

  // Deux familles sur quatre : urgence, menace, demande, gain.
  function findPressure(normalized) {
    const matches = rule('TextHeuristicsAnalyzer.Families').map(([, pattern], i) => {
      if (!cache.has('f' + i)) cache.set('f' + i, compile(pattern));
      return cache.get('f' + i).exec(normalized.text);
    }).filter(Boolean);
    return matches.length >= 2 ? { rule: 'TEXT_URGENCY_COERCION', value: '', ranges: matches.map((m) => range(normalized, m)) } : null;
  }

  function checkSms(text, links) {
    const found = [];
    const whole = normalize(text);
    const pressure = findPressure(whole);
    if (pressure) found.push(pressure);

    const official = (l) => l.url && (isOfficial(l.url.hostname.replace(/\.$/, ''))
      || rule('SmsLureAnalyzer.GovernmentSites').some((site) => isUnder(l.url.hostname.replace(/\.$/, ''), site)));
    if (links.length > 0 && links.every(official)) return found;

    // Les mots de l'adresse sont déjà jugés par les règles sur les liens.
    let body = text;
    for (const l of links) for (const part of [l.shown, l.shown.replaceAll('http://', '')]) if (part) body = body.replaceAll(part, ' '.repeat(part.length));

    const n = normalize(body);
    const message = n.text.replace(/[یى]/g, 'ي').replaceAll('ک', 'ك').replaceAll('ة', 'ه').replace(/([a-z])0([a-z])/g, '$1o$2');
    const test = (name) => regex('SmsLureAnalyzer.' + name).exec(message);
    const add = (rule, m) => found.push({ rule, value: '', ranges: [range(n, m)] });

    const trouble = test('HasPhoneTrouble');
    if (trouble && (test('HasRelative') || test('BrokenThenNew'))) {
      add('SMS_FAKE_RELATIVE', trouble);
      const money = test('HasSendMoney');
      if (money) add('SMS_MONEY_REQUEST', money);
    }

    const code = !test('NeverShare') && test('HasAskCode');
    if (code) add('SMS_DATA_REQUEST', code);

    if (links.length === 0 && !test('HasContact') && !test('HasNumber')) return found;
    if (links.length === 0 && test('KnownContact') && !test('HasNumber')) return found;

    rule('SmsLureAnalyzer.Lures').forEach(([name, , pattern], i) => {
      if (!cache.has('l' + i)) cache.set('l' + i, compile(pattern));
      const m = cache.get('l' + i).exec(message);
      if (m) add(name, m);
    });
    return found;
  }

  // ---------- Documents ----------

  // Le texte affiché est une adresse, mais le lien mène ailleurs.
  function mismatch(link) {
    const shown = regex('LinkChecker.ShownDomain').exec(link.visible ?? '')?.[2];
    if (!shown || !link.url || rule('LinkExtractor.FileExtensions').includes(shown.split('.').at(-1).toLowerCase())) return null;
    return mainDomain(shown) === mainDomain(link.url.hostname) ? null : shown;
  }

  /** Document déjà lu par fichiers.js : { name, text, links: [{ target, visible, qr }], active, scan, locked }. */
  function analyzeDocument(doc) {
    const links = doc.links.map((l) => ({ ...l, url: parseUrl(l.target) })).filter((l) => l.url);
    const proofs = [];
    let text = '';
    links.forEach((link, i) => {
      const start = text.length;
      const shown = i < 30; // la suite est analysée, mais pas affichée
      if (shown) text += link.target + '\n';
      const add = (rule, value, mark) => {
        const at = mark ? text.toLowerCase().indexOf(String(mark).toLowerCase(), start) : -1;
        proofs.push({ rule, value, ranges: !shown ? [] : [at >= 0 ? [at, at + mark.length] : [start, text.length - 1]] });
      };
      for (const f of checkUrl(link.url).slice(0, 20)) if (rule('Weights')[f.rule]?.Document !== undefined) add(f.rule, f.value, f.mark);
      if (link.qr) add('QR_CODE_LINK', link.url.hostname, link.url.hostname);
      const other = mismatch(link);
      if (other) add('LINK_TEXT_MISMATCH', other, link.url.hostname);
    });

    const split = text.length;
    if (doc.active) proofs.push({ rule: 'DOC_ACTIVE_CONTENT', value: doc.active, ranges: [] });
    const n = normalize(doc.text.slice(0, 100000));
    const pressure = findPressure(n);
    if (pressure) proofs.push({ ...pressure, ranges: pressure.ranges.filter((r) => r[1] <= MAX).map(([a, b]) => [a + split, b + split]) });

    return finish('Document', text + doc.text.slice(0, MAX), proofs, links, {
      split, name: doc.name, scan: doc.scan, locked: doc.locked, cut: doc.text.length > MAX || links.length > 30,
    });
  }

  // ---------- Entrée ----------

  // « hxxps://site[.]com » est la forme désamorcée d'un lien : on la comprend aussi.
  const rearm = (text) => text.replace(/\bhxxp/gi, 'http').replace(/\[\.\]|\(\.\)|\[dot\]/gi, '.').replace(/\[:\]/g, ':');
  const disarm = (text) => text.replace(/http(s?):\/\//gi, 'hxxp$1://');

  function detectType(text) {
    text = text.trim();
    if (/\s/.test(text)) return 'Sms';
    if (/^https?:\/\//i.test(text)) return 'Url';
    return parseUrl(text) && /^[^\s@]+\.[^\s@.]{2,}/.test(text) ? 'Url' : 'Sms';
  }

  function analyze(input, forcedType) {
    const text = rearm(input).slice(0, MAX);
    const type = forcedType ?? detectType(text);
    const links = type === 'Url' ? [{ shown: text.trim(), start: text.indexOf(text.trim()), url: parseUrl(text) }] : findLinks(text);
    if (type === 'Url' && !links[0].url) return null;

    const proofs = [];
    const lower = text.toLowerCase();
    for (const link of links) {
      if (!link.url) continue;
      for (const f of checkUrl(link.url)) {
        const at = lower.indexOf(String(f.mark).toLowerCase(), link.start);
        const inside = f.mark && at >= 0 && at + f.mark.length <= link.start + link.shown.length;
        proofs.push({ rule: f.rule, value: f.value, ranges: [inside ? [at, at + f.mark.length] : [link.start, link.start + link.shown.length]] });
      }
    }
    if (type === 'Sms') proofs.push(...checkSms(text, links));

    return finish(type, text, proofs, links, { cut: input.length > MAX });
  }

  // Une règle ne compte qu'une fois. Les preuves les plus fortes d'abord.
  function finish(type, text, proofs, links, extra) {
    const weights = rule('Weights'), kept = new Map();
    for (const p of proofs) {
      if (kept.has(p.rule)) continue;
      const points = weights[p.rule]?.[type];
      if (points === undefined) throw new Error(`Pas de points pour ${p.rule} (${type})`);
      kept.set(p.rule, { ...p, points });
    }

    const signals = [...kept.values()].sort((a, b) => b.points - a.points);
    const score = Math.max(0, Math.min(100, signals.reduce((sum, s) => sum + s.points, 0)));
    return {
      ...extra, type, text, score, signals,
      level: score >= 70 ? 'high' : score >= 30 ? 'mid' : 'low',
      hosts: [...new Set(links.filter((l) => l.url).map((l) => l.url.hostname))],
    };
  }

  globalThis.Sannara = { analyze, analyzeDocument, disarm, detectType };
})();
